## Count the letters that appear an odd number of times

Every palindrome can hold at most one letter without a partner: the one in its middle. All other letters sit in matching pairs. So if `s` has `m` letters with an odd count, it needs at least `m` palindromes. Splitting a pair apart into two single letters always adds a palindrome, so any number from `m` up to the length of `s` is reachable.

The upper bound is the length itself, because every palindrome needs at least one letter.

So the answer is true exactly when `m <= k <= len(s)`.

To find `m`, flip a flag for each letter as you scan. A letter seen an even number of times ends up unflagged, and one seen an odd number of times stays flagged.

Take `carrace` with `k = 2`. The flagged set after each letter:

| Letter | Flagged after | Count |
|---|---|---|
| c | c | 1 |
| a | c, a | 2 |
| r | c, a, r | 3 |
| r | c, a | 2 |
| a | c | 1 |
| c | (none) | 0 |
| e | e | 1 |

Only `e` is left, so `m = 1`. Since `1 <= 2 <= 7`, the answer is true.

The scan reads each letter once: O(n) time. The flags cover at most 26 letters: O(1) space.
