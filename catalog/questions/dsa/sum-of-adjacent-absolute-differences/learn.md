## Pattern

Divide and conquer: split the range in the middle, solve each half the same way, and add what the split itself separates.

## Key insight

After a split, every neighbouring pair is inside the left half, inside the right half, or is the one crossing pair. The halves count their own pairs, so the range only adds its crossing pair.

## Questions that lead there

1. Show `question`. Which pairs are in the range, and what is the difference of each?
2. How would you add them up with a plain loop? How many pairs does it read?
3. Could any method read fewer pairs than that? So what is recursion for here?
4. What is the sum of a range that holds one value?
5. Show `split-and-add`, and step to the first split. Which pairs are inside the blue half, and which are inside the orange half?
6. Which pair is in neither half? Who should count it?
7. Step on. What does the smaller range do with its own crossing pair?
8. At the last step, how many arrows does each pair have? Why never two, and why never none?
9. Show `crossing-left-out`. What does each half see, and what does the whole range return?
10. How many calls wait at once when every range is halved? What if each call only took one value off the front?

## Traps

- **Leaving the crossing pair out.** Ask: "Which half holds both of these values?" Let them run `pair-only`.
- **Counting the wrong pair at the split.** Ask: "What are the indices of the last value on the left and the first value on the right?" Let them run `example-1`.
- **Starting the right half at the middle index.** Ask: "With two values, is the right half any smaller than the range?" Let them run `pair-only`.
- **Stopping only at two values.** Ask: "What happens when a half holds one value?" Let them run `single-index`.
- **Adding the whole list.** Ask: "Which values are outside lo and hi?" Let them run `sub-window`.
- **Forgetting the absolute value.** Ask: "What does a drop from 100 to 80 add?" Let them run `falling`.

## Prerequisites

- A function that calls itself on a smaller input, and where it stops.
- Finding the middle of two indices.
- The absolute value of a difference.
