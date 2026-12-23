## Pattern

Prefix sum in one variable: a single pass that keeps the total of everything before the current position.

## Key insight

The whole total is always the left side, plus the number here, plus the right side. So once you know the whole total and the left side, two subtractions give the right side. Nothing is added up again.

## Questions that lead there

1. Show `question`. Pick a position. Which two totals decide whether it works, and which number is in neither?
2. What is the total before position 0?
3. How would you test every position with no cleverness? Show `both-sides`, then step through it.
4. How many additions is that for 10,000 numbers?
5. Compare one row of the grid with the next. Which numbers change sides?
6. So how do you keep the left total up to date as you move along?
7. You know the total of the whole list and the left total. What is the right total? Show `running-left`, then step through it.
8. At position 2 the right total went up, from 11 to 12. Why? Does that break anything?
9. When can you say there is no answer? Show `no-balance`, then step through it.
10. Should `left` take in the number here before you compare, or after? Show `own-on-left`, then step through it.

## Traps

- **Counting the number at the position on its left.** Ask: "Which side does this number belong to?" Let them run `pivot-with-value`.
- **Skipping the first position.** Ask: "What is the left total at position 0?" Let them run `pivot-at-start`.
- **Forgetting that the answer is the leftmost.** Let them run `zero-runs-leftmost` and ask which position they return.
- **Stopping once left is bigger than right.** Ask what a negative number does to each total. Let them run `value-limits-pivot`: left is already bigger at position 0, and the match comes at the end.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a total while you walk through a list.
