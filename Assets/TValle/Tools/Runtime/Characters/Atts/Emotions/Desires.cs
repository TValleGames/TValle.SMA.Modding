using Assets.TValle.Tools.Runtime.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.Atts.Emotions
{
    [TValleDoLocalizeEnum]
    public enum Desires
    {

        All = -1, 
        [Label("none", Language.en)]
        None = 0,
        [Label("crotch", Language.en)]
        Crotch,
        [Label("ass", Language.en)]
        Ass,
        [Label("breasts", Language.en)]
        Breast,
        [Label("mouth", Language.en)]
        Mouth
    }
}
