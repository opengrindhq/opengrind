## Try every cut point

Every valid answer has a cut point: a place in the string, from before the first character to after the last, where the 1s to its left stop and the 0s to its right begin. Every 0 before the cut and every 1 at or after it must be removed. Those removals are forced. If any two of them sit side by side, that cut point fails. The string works when some cut point has no such pair.

Trying each of the N + 1 cut points, and building its removal list each time, costs O(N) per cut point. That is O(N^2) time and O(N) space.

## Check cut points with two passes

Three facts make each cut point cheap to check:

- The zeros before a cut sit side by side only if two neighbours before the cut are both 0. One pass from the left can record this for every cut point.
- The ones from a cut onward sit side by side only if two neighbours from the cut on are both 1. One pass from the right can record this for every cut point.
- A cut between a 0 and a 1 always removes two neighbours, so that cut never works.

Scan the cut points from left to right and stop at the first one that works. Two passes and one scan give O(N) time and O(N) space for the two flag arrays.

Walkthrough on `1001`. The cut before the first character has no zeros in front of it, so only the 1s matter. Those are at indices 0 and 3, and they are not side by side. Remove both and the rest is `00`, which is in order. The answer is true, found at the very first cut point, so no other cut needs checking.
