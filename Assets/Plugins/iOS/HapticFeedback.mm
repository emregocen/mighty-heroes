// Native iOS haptic feedback for MightyHeroes.Core.Haptics.IosHapticService.
// Generators are created once and prepared after each use so the next
// feedback plays without delay. Called from Unity's main thread.

#import <UIKit/UIKit.h>

static UISelectionFeedbackGenerator* s_selectionGenerator = nil;
static UIImpactFeedbackGenerator* s_impactGenerators[3] = { nil, nil, nil };

static UIImpactFeedbackStyle ImpactStyleFromIndex(int style)
{
    switch (style)
    {
        case 0: return UIImpactFeedbackStyleLight;
        case 1: return UIImpactFeedbackStyleMedium;
        default: return UIImpactFeedbackStyleHeavy;
    }
}

extern "C"
{
    // Plays the light selection tick used when a tile joins the chain.
    void MightyHeroes_PlaySelectionHaptic()
    {
        if (s_selectionGenerator == nil)
            s_selectionGenerator = [[UISelectionFeedbackGenerator alloc] init];

        [s_selectionGenerator selectionChanged];
        [s_selectionGenerator prepare];
    }

    // Plays an impact: 0 = light, 1 = medium, 2 = heavy.
    void MightyHeroes_PlayImpactHaptic(int style)
    {
        int index = style < 0 ? 0 : (style > 2 ? 2 : style);

        if (s_impactGenerators[index] == nil)
            s_impactGenerators[index] = [[UIImpactFeedbackGenerator alloc] initWithStyle:ImpactStyleFromIndex(index)];

        [s_impactGenerators[index] impactOccurred];
        [s_impactGenerators[index] prepare];
    }

    // Plays `count` impacts of the given style, `interval` seconds apart, timed on the main queue.
    void MightyHeroes_PlayImpactBurst(int style, int count, double interval)
    {
        for (int i = 0; i < count; i++)
        {
            dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(i * interval * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{
                MightyHeroes_PlayImpactHaptic(style);
            });
        }
    }
}
