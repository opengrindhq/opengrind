## Pattern

A window of fixed size over a list, where counting the windows means counting the places it can start.

## Key insight

A group of five is fixed by its start. The starts run from 0 to the length minus five with no gaps, so there are length minus four of them, or none for a short list.

## Questions that lead there

1. Show `question`. The bracket marks one run of five. Is there another?
2. Can two groups share elements? Do both count?
3. If you know where a group starts, what else do you need to know to find it?
4. How would you count the groups with a loop? Show `every-start`, then step through it.
5. Which starts failed? Would that change if the values were different?
6. So where does the last group always sit? Show `last-group` up to the last group.
7. The last start is position 2. How many starts is that? Now show every start that fits.
8. What does the same sum give for a list of two elements? What should the answer be?

## Traps

- **Taking the last start as the count.** Subtracting five gives a position, and position 0 is a start too. Let them run `exactly-five`.
- **Going below zero.** Ask: "What does your sum give for two elements?" Let them run `two-elements`.
- **Cutting the list into separate blocks.** Ask whether one element can be in two groups. Let them run `example-1`.
- **Counting equal groups once.** Groups at different positions are different, even with the same values. Let them run `eight-twos`.

## Prerequisites

- Lists and positions that count from 0.
- A loop over a list.
