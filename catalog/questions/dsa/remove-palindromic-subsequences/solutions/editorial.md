## Check whole palindrome

The critical word in the problem statement is **subsequence**, not substring. A subsequence does not have to be contiguous; we can delete any selection of characters while keeping their relative order.

Furthermore, the string contains only two distinct characters: `'a'` and `'b'`.

This leads to a key observation:
1. All `'a'` characters together form a string of identical letters (e.g., `"aaaa"`), which is inherently a palindrome.
2. Similarly, all `'b'` characters together form a palindrome (e.g., `"bbbb"`).

Therefore, any non-palindromic string can always be cleared in at most 2 steps:
- Step 1: Delete all occurrences of `'a'`.
- Step 2: Delete all remaining occurrences of `'b'`.

If the entire string `s` is already a palindrome from start to finish, the entire string can be removed in a single operation, which takes 1 step.

Since the constraints specify `1 <= s.length <= 1000`, the string is never empty. Thus, the answer is always either:
- 1, if `s` is a palindrome.
- 2, if `s` is not a palindrome.

### Walkthrough

Consider `s = "bba"` (Example 2):
1. Check if `s` is a palindrome: comparing the first character `'b'` with the last character `'a'`, they differ, so `"bba"` is not a palindrome.
2. Since it is not a palindrome, it cannot be cleared in 1 step.
3. We can remove the subsequence `"bb"` in step 1, leaving `"a"`, and remove `"a"` in step 2.
4. Return 2.

### Complexity

- Time: O(n), where `n` is the length of `s`, to check if the string reads the same forwards and backwards.
- Space: O(1) auxiliary space using two pointers to compare characters from both ends.
