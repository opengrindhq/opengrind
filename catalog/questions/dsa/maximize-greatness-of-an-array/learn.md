## Pattern

Greedy matching by size: sort, then walk the values to beat and the values to hand out together.

## Key insight

In sorted order, each value needs comparing with one original value only, the smallest still waiting. If it only ties, it beats nobody waiting. If it is bigger, it should go there, since every later value is at least as big.

## Questions that lead there

1. Show `question`. Which values could go under the 1 and win? Which would you spend there?
2. Take the positions one at a time. Which value should each one use? Show `smallest-winner`, then step through it.
3. How many pairs did that look at? How many is it for 100,000 values?
4. We only return a count. Does the order of the positions matter?
5. Now sort. What if the largest value always goes to the smallest original value? Show `both-ends`, then step through it. Which value was wasted, and on what?
6. Start from the small end instead. If a value can't beat the smallest one waiting, can it beat any other one waiting?
7. If it can beat that one, why is it safe to spend it there?
8. So how many comparisons does each value need? Show `walk`, then step through it.
9. In the last step, why can't the originals still waiting win?

## Traps

- **Counting a tie as a win.** Ask: "Is an equal value strictly greater?" Let them run `equal-pair`.
- **Sending the largest value against the smallest.** Ask: "What else could have beaten the smallest value?" Let them run `spread-four`.
- **Moving the waiting position on a tie.** Ask: "Has the waiting value been beaten yet?" Let them run `example-3`, where the very first comparison is the 1 against itself, a tie.
- **Taking the first bigger value, not the smallest.** Ask what is left for the bigger positions. Let them run `example-3`, where the 2 would take the 9.

## Prerequisites

- Sorting a list of numbers.
- Walking two positions through a sorted list in a single pass.
- Saying why a greedy choice is safe, at least informally.
