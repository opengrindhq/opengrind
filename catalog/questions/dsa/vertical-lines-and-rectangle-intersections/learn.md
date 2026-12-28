## Pattern

Sort once, then answer each range question with two binary searches: the count before the right end minus the count up to the left end.

## Key insight

In sorted order, the lines inside a rectangle stand side by side. So the number inside is the lines before the right side, minus the lines on or left of the left side.

## Questions that lead there

1. Show `question`. Pick one line and one rectangle. What decides whether they cross?
2. Do the heights ever change the answer? Why is it always two points or none?
3. What is the simplest way to get the total? Show `every-line`, then step through it.
4. How many checks is that for 100,000 lines and 100,000 rectangles?
5. Do you need to know which lines are inside, or only how many?
6. If the lines were in order, where would the ones inside a rectangle be?
7. You know how many lines are before the right side. Which of those are not inside? Show `side-counts`, then step through it.
8. In its first step, a line lies on the right side and two lie on the left side. How does each one stay out of the answer?
9. How can you find one of those counts without reading every line? Show `halving`, then step through it.
10. That search used `<=`. What must the search for the right side use, and why?

## Traps

- **The same search at both sides.** Using "less than" for the left side too never takes away the lines on it. Ask what should happen to a line exactly at the left side. Let them run `edge-only`.
- **Counting a line on the right side.** Using "less than or equal" for the right side lets it in. Let them run `touching-rects`.
- **One point for each line.** Ask how many sides a line crosses on its way through. Let them run `single-crossing`.
- **Searching a list that is not in order.** Half the list can only be settled when the lines are sorted. Let them run `reversed-lines`.
- **A total that is too small to hold the answer.** Ask for the largest possible total before they pick its type. Let them run `full-field`.

## Prerequisites

- Sorting a list of numbers.
- Binary search on a sorted list.
