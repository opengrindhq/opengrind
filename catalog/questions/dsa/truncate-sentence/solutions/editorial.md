## Scan to the k-th space

Each space in the sentence ends one word. So if you walk from the left and count spaces, the `k`-th space comes right after the `k`-th word. Return everything before it.

Walk the characters once. Each time you see a space, add one to the count. When the count reaches `k`, return the part of the sentence before that space. If the walk ends before the count reaches `k`, then there are fewer than `k` spaces, which means `k` is the number of words. In that case the whole sentence is the answer.

The walk looks at each character once, so this takes O(n) time. The result is a piece of the input, so the extra work is O(n) for the returned string.

Walk through `pack my box with five dozen jugs` with `k = 6`. The spaces come after `pack`, `my`, `box`, `with`, `five` and `dozen`. The sixth space comes after `dozen`, so the answer is `pack my box with five dozen`.

With `k = 1`, the first space ends the first word, so the answer is just the first word.
