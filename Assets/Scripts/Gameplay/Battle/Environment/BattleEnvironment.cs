using System;
using System.Collections.Generic;
using MightyHeroes.Core.Logging;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace MightyHeroes.Gameplay.Battle.Environment
{
    /// <summary>
    /// Root component of an environment scene (for example Env_Dungeon). The
    /// environment scene holds only art, lighting and battle sites; all battle
    /// systems live in BattleScene, which is loaded additively on top of it.
    ///
    /// Battle sites are found automatically: every BattleSite in this object's
    /// children (active or not) is available, there is no list to maintain.
    /// Site ids must be unique; a duplicate is reported and ignored.
    ///
    /// Also lists the large sections that a site may switch on or off. When a
    /// site lists its own sections, all listed environment sections are
    /// disabled first and only the site's sections are enabled, so the device
    /// does not render the whole dungeon.
    ///
    /// Owns the environment's global post process volume; a level can replace
    /// its profile through ApplyPostProcessProfile.
    /// </summary>
    public sealed class BattleEnvironment : MonoBehaviour
    {
        // FIELDS

        [Tooltip("All large sections of the environment that sites may switch on or off. Optional.")]
        [SerializeField] private GameObject[] _sections = Array.Empty<GameObject>();

        [Tooltip("Global post process volume of this environment. Its profile is the default; a level may replace it.")]
        [SerializeField] private PostProcessVolume _postProcessVolume;

        private readonly Dictionary<string, BattleSite> _sitesById = new Dictionary<string, BattleSite>();
        private BattleSite _firstSite;

        // UNITY CALLBACKS

        private void Awake()
        {
            CollectSites();
        }

        // PUBLIC METHODS

        /// <summary>Finds a site by id. An empty id returns the first site.</summary>
        /// <param name="siteId">Site id from LevelData.</param>
        /// <param name="site">The site when found.</param>
        public bool TryGetSite(string siteId, out BattleSite site)
        {
            if (_firstSite == null)
                CollectSites();

            if (string.IsNullOrEmpty(siteId))
            {
                site = _firstSite;
                return site != null;
            }

            return _sitesById.TryGetValue(siteId, out site);
        }

        /// <summary>
        /// Activates only the sections the site needs. Does nothing when the
        /// site lists no sections.
        /// </summary>
        /// <param name="site">Site the battle is fought at.</param>
        public void ActivateSite(BattleSite site)
        {
            if (site == null || site.ActiveSections.Length == 0)
                return;

            foreach (GameObject section in _sections)
            {
                if (section != null)
                    section.SetActive(false);
            }

            foreach (GameObject section in site.ActiveSections)
            {
                if (section != null)
                    section.SetActive(true);
            }
        }

        /// <summary>
        /// Uses the given profile on the environment volume. The asset itself is
        /// assigned (not a copy), so tuning it in Play mode is saved. A null
        /// profile keeps the volume's own profile.
        /// </summary>
        /// <param name="profile">Level's post process profile.</param>
        public void ApplyPostProcessProfile(PostProcessProfile profile)
        {
            if (profile == null)
                return;

            if (_postProcessVolume == null)
            {
                GameLogger.Warning(LogSourceType.BattleSystem, $"BattleEnvironment: no Post Process Volume assigned on '{name}', level profile '{profile.name}' ignored.");
                return;
            }

            _postProcessVolume.sharedProfile = profile;
        }

        // PRIVATE METHODS

        /// <summary>Registers every BattleSite in the children by its id.</summary>
        private void CollectSites()
        {
            _sitesById.Clear();
            _firstSite = null;

            foreach (BattleSite site in GetComponentsInChildren<BattleSite>(true))
            {
                if (_firstSite == null)
                    _firstSite = site;

                if (_sitesById.ContainsKey(site.SiteId))
                {
                    GameLogger.Error(LogSourceType.BattleSystem, $"BattleEnvironment: duplicate site id '{site.SiteId}' on '{site.name}', ignored.");
                    continue;
                }

                _sitesById.Add(site.SiteId, site);
            }
        }
    }
}
