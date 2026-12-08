## Check each start

Every start index is a candidate. For each one, cut the next `m × k` characters into `m` pieces of `k` letters, count the pieces, and keep the start if the counts match the words. Each check costs O(m · k), and there are about `n` starts, so the total is O(n · m · k) time, with O(m · k) space for the counts. It is correct, and it is the baseline the window approach improves on.

## Slide a window per offset

All words have length `k`. So a run starting at index `i` cuts the text into pieces starting at `i`, `i + k`, `i + 2k`, and so on. Starts that differ by a multiple of `k` cut the text the same way. There are only `k` such families, one for each offset from 0 to `k - 1`.

For each offset, walk the pieces in order and keep a window of pieces with a count for each word. A piece that is not a word clears the window. A piece that pushes its count above the word's count drops pieces from the left until it fits. When the window holds `m` pieces, its left edge is a match. Every piece enters and leaves at most once, so each offset is linear. The total is O(n · k) time, with O(m · k) space.

Take `s = "xabcbcab"` and `words = ["ab", "bc"]`, so `k = 2`. At offset 0 the pieces are `xa`, `bc`, `bc`, `ab`. `xa` is not a word, so the window clears. The next `bc` and `bc` make two copies, one too many, so the window drops its first `bc`. Then `ab` completes two pieces starting at index 4. At offset 1 no run starts, since the pieces `ab`, `cb`, `ca` break the window. The answer is `[4]`.
