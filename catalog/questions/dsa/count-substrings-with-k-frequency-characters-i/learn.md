## Pattern

Sliding window with a count of each letter. For each start, find the first end that works, then count all the later ends with one sum.

## Key insight

Once some letter has `k` copies, every longer substring from the same start has them too. So the first good end settles the whole row: `n - first_end` substrings count.

## Questions that lead there

1. Show `question`. Start at position 0. Which ends give two copies of some letter?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. About how many substrings does a string of 3,000 letters have?
4. Look along one row. Once a cell is green, why does the row stay green?
5. So what is the one thing you need to find for each start?
6. If the first good end is 3 and the string has 5 letters, how many ends work?
7. Now move the start one place right. Could the first good end move left? Why not?
8. So what can you keep from the last start, and what has to come out? Show `first-ends`, then step through it.
9. At start 2, no letter was read. Why does the row still add 2?
10. What should a start add when the string runs out first?

## Traps

- **Counting one substring for each start.** Ask how many ends work from position 0 of `aabbb`. Let them run `example-1`.
- **Asking for more than `k` copies.** Ask whether exactly `k` copies is enough. Let them run `repeat-once-apart`.
- **Leaving the old letter in the counts.** Ask what the counts should hold after the start moves. Let them run `repeat-at-ends`.
- **Counting one end too few.** Ask whether the first good end itself counts. Let them run `single-letter`.

## Prerequisites

- Counting letters in an array of 26 places.
- Counting the positions from `p` to the last one: there are `n - p`.
