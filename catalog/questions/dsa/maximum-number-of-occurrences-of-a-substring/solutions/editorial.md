## Check every allowed length

Try each length from `min_size` to `max_size`. For each length, slide a window across the string, and for each window with at most `max_letters` different letters, add one to its count. The answer is the largest count seen.

This is correct. But it makes a full pass for every length, and each window costs time proportional to its length. With a wide range of lengths, that is up to 26 times the work of the method below.

## Check only the smallest allowed length

Take any piece that qualifies and is longer than `min_size`. Its first `min_size` letters form a shorter piece. That shorter piece uses no more different letters than the long one, so it qualifies too. Every place the long piece starts is also a place where the shorter piece starts, so the shorter piece appears at least as often.

So the best piece is always found among pieces of length `min_size`. Slide one window of that length across the string. Count the pieces that have at most `max_letters` different letters, and keep the largest count.

On the first example, `s = "abcabcab"` with `min_size = 2`: the windows are `ab`, `bc`, `ca`, `ab`, `bc`, `ca`, `ab`. The piece `ab` appears three times, and it has two letters, so it qualifies. The answer is 3.

This takes O(n * min_size) time, since each window is at most 26 letters long, and it uses O(n * min_size) space for the table of pieces.
