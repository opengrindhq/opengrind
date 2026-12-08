## Remove the first bad pair, then scan again

Look for the first pair of neighbours that are the same letter in different cases. Remove it, and start the scan from the beginning. Repeat until a full scan finds no pair.

Each removal can create a new pair further along the string, so the scan has to start over each time. There are at most `n / 2` removals, and each one costs a full scan and a copy of the string. That is O(n²) time and O(n) space.

## Keep the survivors on a stack

Walk the letters once and keep the ones that survive so far, last one on top. For each new letter, compare it with the top. If the top is the same letter in the other case, remove the top. Otherwise, keep the new letter on top.

This works because only the top can pair with the new letter. When the top is removed, the letter under it becomes the new top, and it is compared next. So every pair that appears after a removal is found. Each letter is pushed once and popped at most once, so the cost is O(n) time and O(n) space.

On the first example, `s = "aBbCcdD"`:

| Letter | Top before | Action | Kept after |
|---|---|---|---|
| a | none | push | a |
| B | a | push | a B |
| b | B | match, pop | a |
| C | a | push | a C |
| c | C | match, pop | a |
| d | a | push | a d |
| D | d | match, pop | a |

The kept letters are `a`, so the answer is `"a"`.

With at most 100 letters, even the first method is fast enough here.
