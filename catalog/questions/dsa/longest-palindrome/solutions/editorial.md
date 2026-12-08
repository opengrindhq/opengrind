## Sort the letters and count each run

Sorting puts equal letters side by side, so each letter becomes one run whose length is its count. From each run take the largest even part, which is the count rounded down to an even number. If any run was odd, one letter is left over, and it can sit in the centre. This is correct: O(n log n) time, O(n) space.

## Count each letter in a table

The sort is more work than needed. Count each letter once with a table. Every even count can be used completely, as mirrored pairs. An odd count leaves one letter spare, and one spare letter is enough for the centre, so the answer adds 1 once, when any count was odd. With at most 52 distinct letters the table is constant size: O(n) time and O(1) extra space.

On the first example, `s = "racecar"`:

| Letter | Count | Pairs used | Odd? |
|---|---|---|---|
| r | 2 | 2 | no |
| a | 2 | 2 | no |
| c | 2 | 2 | no |
| e | 1 | 0 | yes |

The pairs add up to 6, and one odd letter adds 1, so the answer is 7. The whole word is one such palindrome.
