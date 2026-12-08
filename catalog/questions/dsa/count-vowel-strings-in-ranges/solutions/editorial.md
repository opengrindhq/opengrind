## Scan the range for every query

For each query `[l, r]`, look at each word from `l` to `r` and count the ones that start and end with a vowel. This is correct and simple. But a query can cover every word, and there can be 100,000 queries: O(n · q) time in the worst case, O(1) space.

## Count up to each position once

Do the vowel test once per word. Store `running[i]`, the number of qualifying words among the first `i` words. Then the count for a query `[l, r]` is `running[r + 1] - running[l]`: the total up to and including `r`, minus the total before `l`.

The test is the same for every word, so it is done once for each of the n words. After that each query costs one subtraction: O(n + q) time, O(n) space.

Walk through the first example, `words = [uoa, bcd, ee, iao, ka]`. The flags are `1, 0, 1, 1, 0`, so `running` is `0, 1, 1, 2, 3, 3`. For the query `[1, 3]`, the answer is `running[4] - running[1] = 3 - 1 = 2`, which counts `ee` and `iao`. For `[0, 4]`, it is `running[5] - running[0] = 3`.

The shortcut only works because every word's count is the same whichever query asks for it.
