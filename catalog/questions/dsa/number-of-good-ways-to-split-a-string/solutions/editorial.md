## Recount both sides at every cut

For each cut, count the different letters on the left and on the right, then compare the two counts. There are n - 1 cuts, and each count takes O(n) time, so this is O(n²). It is correct, but too slow for 100,000 letters.

## Sweep from the right, then from the left

Moving the cut one step right adds one letter to the left side, so the left count only grows. The right count for every cut can be worked out ahead of time, in one sweep from the far end. So:

1. Sweep from the right, adding each letter to a set, and record the set's size. `right[i]` is the number of different letters in `s[i:]`.
2. Sweep from the left, adding each letter to a second set. After adding `s[i]`, the cut sits after position `i`, so the right side is `s[i + 1:]`, with count `right[i + 1]`. Count the cut when the two sizes match. Stop before the last letter, so the right side is never empty.

Walk through `ababa`. From the right, `right` is 2 for `ababa`, 2 for `baba`, 2 for `aba`, 2 for `ba`, and 1 for `a`. In the left sweep:

- After `a`, the left count is 1. The right side `baba` has 2, so no.
- After `ab`, the left count is 2. The right side `aba` has 2, so yes.
- After `aba`, the left count is 2. The right side `ba` has 2, so yes.
- After `abab`, the left count is 2. The right side `a` has 1, so no.

The answer is 2.

The two sweeps take O(n) time. The right counts take O(n) space, and each set holds at most 26 letters.
