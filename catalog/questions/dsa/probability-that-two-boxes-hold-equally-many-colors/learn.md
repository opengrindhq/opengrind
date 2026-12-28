## Pattern

Dynamic programming over the colors, where each state carries the number of ways to reach it.

## Key insight

After some colors are placed, the rest only need three numbers: the balls in box one, and the colors in each box. All the choices that agree on those three share one line, and their ways add up.

## Questions that lead there

1. Show `question`. What decides whether the two boxes match?
2. Does the order of the balls inside a box matter? So what is equally likely here?
3. How many sets of balls could box one get, with 4 balls in all?
4. If you know only how many balls of each color box one has, can you tell how many colors each box holds?
5. One of two C balls goes into box one. How many ways is that? Show `every-choice`, then step through it.
6. How many choices are there with eight colors of six balls?
7. Go back to the choices "B and one C" and "A and one C". What is the same about them before C is placed?
8. What is the least you must remember before placing the next color?
9. Two choices agree on all of that. What happens to their ways? Show `one-line`, then step through it.
10. Which lines count at the end, and what do you divide by?

## Traps

- **Counting each choice once.** Ask: "Either ball could be the one in box one. How many ways is that?" Let them run `single-color-pair`.
- **Adding a color to both boxes every time.** Ask what box two holds when every ball of a color went into box one. Let them run `lopsided-pair`.
- **Counting a color for one box only.** Ask which boxes hold a color whose balls are divided between them. Let them run `equal-trio`.
- **Stopping one ball short of a full box one.** Ask how many balls box one must hold at the end. Let them run `max-color-pair`.
- **Adding up lines that never filled box one.** Ask whether a box one that is short of balls can happen. Let them run `example-1`: the result comes out above 1.
- **Replacing a line's ways instead of adding to them.** Ask what happened to the choices that got there first. Let them run `singles-four`.

## Prerequisites

- Binomial coefficients: the number of ways to take `c` things out of `count`.
- A map from a state to a number.
- Probability as matching outcomes divided by all equally likely outcomes.
