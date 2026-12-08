## One pass with two flags

A steady list can't contain both a climb and a drop. So walk the neighbouring pairs once, from left to right, and remember two facts: has a step gone up, and has a step gone down. A step that stays level changes neither fact, so equal neighbours are fine in either direction.

As soon as both facts are true, the list can't be steady, and the answer is `false`. Nothing later can undo a fact already set, so stopping early is safe. If the walk ends without both, the list has only climbed, only fallen, or stayed level, and the answer is `true`.

A list with one value has no pairs at all. Both flags stay false, so the answer is `true`.

Take `[3, 8, 5, 9]`. The pair `3, 8` climbs, so the climb flag is set. The pair `8, 5` drops, so the drop flag is set too. Both are true at that point, and the function returns `false` before it even looks at the last pair `5, 9`.

Each pair is looked at once, so the time is O(n). Only the two flags are stored, so the space is O(1).
