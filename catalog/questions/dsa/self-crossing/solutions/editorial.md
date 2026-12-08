## Walk every metre

Walk the path one unit at a time. Keep a set of every point visited, starting with the origin. The first time a step lands on a point already in the set, the path has touched itself, so return true. If the walk ends without that, return false.

This is exact, because every turn happens at a whole-number point, so every crossing lands on a unit step. But the walk takes as many steps as the total length of the path, which can reach billions here. That is O(S) time and O(S) space, where `S` is the total distance walked.

## Check the last few legs

Crossings are local. A path that keeps turning the same way can only meet a leg that is close behind it. So the new leg only needs checking against the legs three, four and five back. Count back from the new leg: the leg just before it is one back. Each case is a comparison of lengths:

- **Cut across the leg three back.** The new leg is at least as long as the leg two back, and the leg one back is no longer than the leg three back.
- **Land on the leg four back, closing a loop.** The legs one back and three back are equal, and the new leg plus the leg four back reaches the leg two back.
- **Wrap around to the leg five back.** The leg two back is at least as long as the leg four back, the leg one back is no longer than the leg three back, the legs one back and five back together reach the leg three back, and the new leg plus the leg four back reaches the leg two back.

Walk through `distance = [6, 2, 1, 3, 4]`. Take the new leg of length 3 (the fourth leg). The leg two back has length 2, and 3 is at least 2. The leg one back has length 1, no longer than the leg three back, which is 6. So the new leg cuts across the first leg, 5 steps up it, and the answer is true.

One pass over the legs, with constant work for each, gives O(n) time and O(1) space.
