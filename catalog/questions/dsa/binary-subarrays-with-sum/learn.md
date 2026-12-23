## Pattern

A running total from the front of the list, and a map that counts how many times each total has come up.

## Key insight

A stretch's sum is the running total at its end minus the running total just before its start. So the stretches that end here and sum to the goal are counted by one question: how many times did the current total minus the goal come up before?

## Questions that lead there

1. Show `question`. Can you find a stretch that adds up to 2? Is there another?
2. How would you count them all with no cleverness? Show `every-stretch`, then step through it.
3. How many stretches is that for 30,000 numbers?
4. In that picture, two stretches with the same end both sum to 2. What number makes that happen?
5. Keep one total from the front of 1, 0, 1, 1. What is it after each number?
6. The total at the end is 3, and before the 0 it was 1. What does the stretch 0, 1, 1 sum to?
7. So if the total now is 3 and the goal is 2, what must the total have been before a stretch that counts?
8. How could you know how many times that total came up, without looking back? Show `running-totals`, then step through it.
9. Why does the table start with total 0 counted once?
10. Which comes first at each number: looking up, or counting the new total? What breaks when the goal is 0?
11. Could a sliding window count them instead? Show `at-most`, then step through it. What do the red cells have in common?

## Traps

- **Leaving out the empty start.** Ask: "Can a stretch begin at the first position?" Let them run `lone-one`.
- **Counting every stretch up to the goal.** Ask: "Does a stretch that sums to one less count?" Let them run `repeated-total`, then show the sliding window picture and step through it.
- **Remembering only whether a total came up.** Ask: "If the needed total came up twice, how many stretches end here?" Let them run `repeated-total`.
- **Counting the new total before the lookup.** With goal 0, each number then finds its own total. Let them run `lone-zero-goal-zero`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map from a key to a count.
