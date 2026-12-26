## Pattern

Two pointers that start together at `k` and move apart. Each step makes a greedy choice: take in the higher neighbour.

## Key insight

A window that takes in the lower neighbour but stops before the higher one can always add the higher one. It gets longer, and its smallest value stays the same. So the higher neighbour can come first every time.

## Questions that lead there

1. Show `question`. Which two things decide a window's score?
2. How would you find the best good window with no cleverness? Show `every-window`, then step through it.
3. How many good windows can there be for 100,000 values?
4. When a window takes in one more value, what can happen to its smallest value? Can it ever go up?
5. Show `two-neighbours` up to the window. Which two values could it take in next?
6. Take in only the lower one. What is the smallest value now?
7. Now add the higher one as well. What happens to the smallest value, and to the score? Show the last part.
8. So which windows can you rule out without measuring them?
9. Where do you start, and what do you do at each step? Show `widen`, then step through it.
10. The score drops from 8 to 6 on the way. Why not stop there?
11. What if one side runs out, or the two neighbours are equal?

## Traps

- **Finishing the left side first.** Ask: "What's on the right side, and is it higher?" Let them run `left-first-trap`.
- **Stopping at the first drop.** Ask whether a lower value can lead to a much longer window. Let them run `stop-dip-trap`.
- **Measuring before growing, never after.** The last window goes uncounted. Let them run `limit-pair`.
- **Stopping when one side runs out.** The other side may still have values to take. Let them run `flat-six`.

## Prerequisites

- Arrays and index ranges.
- Keeping a smallest value up to date as values arrive.
- Saying why a greedy step is safe, at least informally.
