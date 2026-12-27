## Pattern

Binary search on the answer. Pick a day, then spread from the top row over dry cells to check whether you can still cross.

## Key insight

Flooding only takes dry cells away. So the days are a run of good ones followed by a run of bad ones, and one check in the middle settles every day on one side of it.

## Questions that lead there

1. Show `question`. What does the number in each cell mean? Which cells are flooded after day 5?
2. Follow the green walk. Which day cuts it, and at which cell?
3. Suppose I ask about one day only, day 4. Where could a walk start?
4. How would you find every cell a walk can get to from there? Show `one-day`, then step through day 4.
5. Step through day 6. How do you know, when it stops, that no walk exists?
6. How would you find the last good day with nothing clever? Show `each-day`, then step through it.
7. Why is it safe to stop at the first bad day? How many checks could that take for 20,000 cells?
8. If day 4 is good, what do you know about days 1, 2 and 3? If day 6 is bad, what about day 7?
9. Which day would you check first? Show `halve-days`. Before each step, ask which days the check will settle.
10. When do you stop, and which of the two days is the answer?

## Traps

- **Starting from the corner only.** Ask: "Where may a walk begin?" Let them run `top-left-first-2x3`, which returns 0 and not 4.
- **Never going up.** Ask: "Could a dry walk have to turn back toward the top?" Let them run `needs-upward-step-5x5`, which returns 10 and not 11.
- **Stepping diagonally.** Ask which four cells are neighbours. Let them run `anti-diagonal-2x2`, which returns 2 and not 1.
- **Returning the first bad day.** Ask what low and high each stand for at the end. Let them run `example-1`, which returns 5 and not 4.

## Prerequisites

- Grids and neighbouring cells.
- A breadth-first search that visits each cell once.
- Binary search over a range of integers.
