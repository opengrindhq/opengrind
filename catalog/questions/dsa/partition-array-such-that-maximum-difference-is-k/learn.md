## Pattern

Greedy grouping: sort the numbers, then fill one group at a time from the smallest number up.

## Key insight

The smallest number left must be in some group, and that group can reach at most k above it. Taking everything in reach costs nothing, so close the group only when a number is too far from its first one.

## Questions that lead there

1. Show `question`. Which two numbers of a group decide whether it is allowed?
2. Does the order the numbers arrive in change which groups are possible?
3. Which number would you place first? What do you know about its group?
4. Show `reach` up to the grey stretch. Which numbers can join 5, and which never can?
5. Could it ever help to leave 6 or 13 out of that group? Now show the last stage.
6. What is the question about the numbers that are left?
7. What could you do once, at the start, so you never search for the smallest number left?
8. Show `walk`, then step through it. Which number does each gap start from?
9. When 14 is too far from 5, how do you know that no later number can join 5?
10. Look at 5, 14 and 30 at the last step. Why can't anyone use fewer groups?
11. What if you measured each number from the one just before it? Show `small-gaps`, then step through it.

## Traps

- **Measuring from the number before.** Ask: "Can many small gaps add up to one wide group?" Let them run `rising`.
- **Skipping the sort.** Ask: "What does the gap look like when the next number is smaller than the group's first?" Let them run `unsorted-trap`.
- **Refusing a gap equal to k.** Ask: "Does 'at most k' allow exactly k?" Let them run `full-range`.
- **Counting a group only when it closes.** Ask: "Who counts the last group?" Let them run `one-number`.

## Prerequisites

- Sorting a list of numbers.
- One pass over a list, keeping a value from an earlier step.
- Saying why a greedy choice is safe, at least informally.
