## Pattern

Count pairs of ends instead of listing substrings: one pass counts the copies, then a formula counts the pairs.

## Key insight

A substring we want is fixed by the copy of the letter it starts at and the copy it ends at, and both can be the same copy. Copy number `k` can end `k` of them, one for each copy so far. So the answer is 1 + 2 + ... + k, which is k * (k + 1) / 2.

## Questions that lead there

1. Show `question`. Which substrings start and end with this letter? Can you name them all?
2. How would you count them with no cleverness at all? Show `every-start-and-end`, then step through it.
3. How many steps is that when the string is 100,000 copies of the same letter?
4. Look at the green cells in that picture. What do their rows and columns have in common?
5. Did the letters between two copies ever change whether a substring counts?
6. Now keep only the copies. When you read the third copy, how many substrings can end there? Show `copies-only`, then step through it.
7. So what do the columns add up to for `k` copies?
8. Can you get that sum without a loop? Show `two-halves` and ask how big the whole rectangle is.
9. What does the formula give when the letter never appears, and when it appears once?

## Traps

- **Pairing only different copies.** One letter alone starts and ends with itself. Let them run `lone-a`: it gives 0, and the answer is 1.
- **Letting any copy start and any copy end.** Multiplying k by k also counts ends that come before the start. Let them run `example-4`: it gives 9, and the answer is 6.
- **Joining only neighbouring copies.** A substring may run past other copies of the letter. Let them run `example-4`: the single letters and the neighbours make 5, and the answer is 6.
- **Using a 32-bit integer.** Let them run `big-all-a`, where the answer is about 5 billion.

## Prerequisites

- Walking a string one letter at a time with a loop.
- Knowing how large a 32-bit integer can get.
