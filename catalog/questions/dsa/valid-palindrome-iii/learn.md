## Pattern

Interval dynamic programming: a table with a cell for every piece of the string, filled so that each piece comes after the shorter pieces inside it.

## Key insight

The fewest removals leave the most letters. So find the longest palindrome that can be kept, and compare the length minus that with the budget. For each piece, look at its two ends. If they match, keep both and add 2 to the piece between them. If they differ, drop one end or the other, and keep the larger answer. Each row needs only the row below it.

## Questions that lead there

1. Show `question`. Which letters would you remove here? How many is that, and is it within the budget?
2. Look only at the first and last letter. If they match, does keeping both ever cost you? What is left to check?
3. If they differ, can both stay? Do you know which one to remove?
4. Show `either-end`, then step through it. At each step, ask what comes off next, and how many removals are left.
5. Which piece came up twice? What happens to the work with a budget of 300?
6. If you remove as few letters as you can, what is true of the letters you keep? So what could you look for instead of counting removals?
7. What should one cell of a table hold? What are the answers for one letter, and for an empty piece?
8. Show `kept`, then step through it. Before each step, ask whether the ends match and which cells it reads.
9. In the last step, how do you get from the letters kept to true or false?
10. Which rows were never read again? How many rows must the code hold at once?

## Traps

- **Dropping the left end on every mismatch.** Ask what happens if the right letter is the one in the way. Let them run `left-drop-trap`.
- **Counting mismatched end pairs.** Ask what is left of abc after one removal. Let them run `count-mismatches-trap`.
- **Using a strict budget check.** Needing exactly the whole budget is still allowed. Let them run `abc-two`.
- **Looking for letters side by side.** Ask whether the palindrome may skip a letter. Let them run `example-1`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops, and a table built row by row.
- A palindrome: a string that reads the same forwards and backwards.
