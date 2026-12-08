### Method: Fixed Sliding Window of Length 3 (Optimal)

A three-character substring starting at index `i`, denoted by `s[i ... i+2]`, is valid if and only if all three characters are distinct from each other:
`s[i] != s[i+1] and s[i] != s[i+2] and s[i+1] != s[i+2]`

Because the window size is constant (`k = 3`), we do not need a hash map or dynamic window adjustments. We simply slide an index `i` from `0` up to `|s| - 3` and evaluate the three character comparisons directly.

If `|s| < 3`, the loop does not run, and the answer is `0`.

#### Walkthrough

Consider the string `s = "abcdef"`:
- The string length is `6`, so `i` runs from index `0` to `3`.
- At `i = 0`: substring `"abc"`, characters `'a'`, `'b'`, `'c'` are distinct `->` count becomes `1`.
- At `i = 1`: substring `"bcd"`, characters `'b'`, `'c'`, `'d'` are distinct `->` count becomes `2`.
- At `i = 2`: substring `"cde"`, characters `'c'`, `'d'`, `'e'` are distinct `->` count becomes `3`.
- At `i = 3`: substring `"def"`, characters `'d'`, `'e'`, `'f'` are distinct `->` count becomes `4`.
- Final answer: `4`.

#### Complexity

- **Time Complexity:** `O(n)` where `n = |s|`. There are `n - 2` windows of size `3`, and each window requires `O(1)` comparisons.
- **Space Complexity:** `O(1)` auxiliary space since only a counter and index variables are maintained.
