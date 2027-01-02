## Pattern

Fix a start, grow the window one element at a time, and keep its smallest and largest value up to date.

## Key insight

Distinct values form a run exactly when they fill every place from the smallest to the largest. So two kept values and a count are enough to test a window.

## Questions that lead there

1. Show `question`. The bracketed values aren't in order. Why does the stretch count?
2. How would you find the longest one with no cleverness at all? Show `every-window` at its start: what does one cell of the grid stand for?
3. Step to the window 2, 4. Which integer is missing, and how can you tell from the smallest, the largest and the count?
4. Could a window with enough values for its places still have an empty place? What does "distinct" do for us here?
5. Step through the rest. Look at the row of values read. What is read more than once?
6. When the window takes in one more element, which values could change the smallest and the largest?
7. So what do you need to keep from one window to the next? Show `one-more`, then step through it.
8. The window 2, 4 isn't a run. Why do we keep growing it?
9. What has to happen to the kept values at a new start?
10. How many windows are there for 5,000 elements, and how much work is each?

## Traps

- **Looking only for rising steps.** Ask: "Do the values have to be in order?" Let them run `trap-wide`.
- **Leaving a start at the first missing value.** Ask what the next element could bring. Let them run `example-4`.
- **Carrying the smallest and largest into the next start.** Ask which elements they describe. Let them run `best-at-ends`.
- **Counting places wrong.** From 2 to 4 there are three places, not two. Comparing `hi - lo` with the length fails on `example-3`, where one element is a run.

## Prerequisites

- Arrays and nested loops.
- Finding the smallest and largest value in one pass.
