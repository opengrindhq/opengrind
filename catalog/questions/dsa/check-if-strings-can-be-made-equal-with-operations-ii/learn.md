## Pattern

Find what a move can never change, then compare only that. Here it is the letters in each group of positions, compared by counting.

## Key insight

An even gap keeps a letter on even positions or on odd ones for good, and inside a group any order can be reached. So the strings match exactly when each group has the same letter counts in both.

## Questions that lead there

1. Show `question`. Which positions can the letter at position 0 reach in one move? And in many moves?
2. How would you settle position 0 of `s2`, if you did the swaps yourself? Show `swaps`, then step through it.
3. Why is it enough to change only `s2`?
4. Show `stuck`, then step through it. The `b` is one place away. Why can't it be used?
5. So what stays the same about a letter, whatever moves you make?
6. Inside the even positions, which orders can you reach?
7. If every order can be reached, what is left to compare? Show `tally-true`, then step through it.
8. What would you expect to see for the strings that got stuck? Show `tally-false`.
9. How many balances are there for a string of 100,000 letters?

## Traps

- **Comparing the letters of the whole strings.** Ask whether the letter at position 1 can ever move to position 0. Let them run `cross-group-trap`.
- **Checking only the even positions.** Let them run `odd-group-differs`.
- **Checking only the odd positions.** Let them run `even-group-differs`.
- **Comparing which letters appear, not how many times.** The counts in a group must match too. Ask what goes wrong with aaaab and aabab: each even group uses a and b, and each odd group only a. Let them run `thirteen-near-miss`.

## Prerequisites

- Counting letters in an array of 26.
- The remainder `i % 2`, for even and odd positions.
