## Keep the longest palindrome

Removing characters costs one each. Whatever you keep must read the same both ways, and every other character has to go. So the cheapest budget is the length of the string minus the longest subsequence that is a palindrome. Compare that with `k`.

To find that subsequence, look at every stretch of the string from `i` to `j`. Let `best(i, j)` be the length of the longest palindromic subsequence inside it. If the outer letters match, both can be kept, so `best(i, j)` is two more than `best(i + 1, j - 1)`. If they differ, one of them can't be kept together with the other, so take the better of `best(i + 1, j)` and `best(i, j - 1)`.

On the first example, `abcdeca` with `k = 2`, the longest palindrome you can keep is `aceca`, made from the letters at positions 0, 2, 4, 5 and 6. That is 5 of the 7 letters, so 2 removals are needed. Since 2 is at most `k`, the answer is true.

Each stretch is computed once, so the work is O(n^2) time. Only the previous row is needed, so O(n) space.

Trying greedy shortcuts, such as always dropping the left letter on a mismatch, can cost extra removals, so the table is needed.
