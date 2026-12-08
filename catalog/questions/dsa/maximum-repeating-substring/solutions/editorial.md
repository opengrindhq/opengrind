## Check increasing concatenations

A pattern `word` repeated `k` times means the string formed by concatenating `word` with itself `k` times. For `word` to be `k`-repeating, this exact concatenated string must appear as a contiguous substring in `sequence`.

Notice that if `word` repeated `k` times exists in `sequence`, then `word` repeated `k - 1` times must also exist, because any subsegment of the concatenated string is itself present. Therefore, we can start with `k = 0` and test whether `word` repeated `k + 1` times exists in `sequence`. While the substring search succeeds, we increment `k` and append another copy of `word`. As soon as the search fails, the last successful value of `k` is the maximum possible.

### Walkthrough

Consider `sequence = "xyzaxyz"` with `word = "xyz"` (Example 2):
1. Start with `k = 0` and `repeated = "xyz"`.
2. Check if `"xyz"` is in `"xyzaxyz"`: yes, at index 0 and index 4. Increment `k` to 1.
3. Append `word`: `repeated = "xyzxyz"`.
4. Check if `"xyzxyz"` is in `"xyzaxyz"`: no. The loop terminates.
5. Return `k = 1`.

Even though `"xyz"` appears 2 separate times in `sequence`, they are separated by `'a'` and cannot form a 2-repeating substring.

### Complexity

- Time: O(n³ / m), where `n` is the length of `sequence` and `m` the length of `word`. The loop runs at most `n / m + 1` times, and each check builds a string of up to about `n` characters and searches for it with a plain scan that can cost O(n²). With a linear-time search each check is O(n), giving O(n² / m). Both are tiny for `n <= 100`.
- Space: O(n) to store the concatenated repeated string.
