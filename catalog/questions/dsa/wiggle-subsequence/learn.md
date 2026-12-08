## Pattern

Count the runs of steps that go the same way. Each run adds one value to the answer.

## Key insight

A run of steps that go the same way can keep just its last value. So the answer is the first value plus one value per run, which is the number of direction changes plus two (or just 1 if every step is flat). Equal neighbours are neither up nor down, so they never start or end a run.

## Questions that lead there

1. What is a step? What is a step between two equal values?
2. In a run of rising values, which of them can you keep?
3. When a zigzag switches from rising to falling, what happens to its length?
4. What do you need to remember about the last step to decide the next one?
5. Does the very first step need a direction assumed in advance?
6. How many times do you need to read the list?

## Traps

- **Counting equal neighbours as a turn.** Ask: "Can a zigzag keep both values of a flat pair?" Let them run `flat-trap`.
- **Assuming the first step goes up.** Ask: "What if the list starts by rising, and the count never starts?" Let them run `rising-start`.

## Prerequisites

- Comparing neighbouring values in a list.
- Keeping a running count with one or two variables.
