## Pattern

One fixed rule, applied again and again to a small state. The states must repeat, so a very long run can be shortened.

## Key insight

The row after a day depends only on the row before it. Once the end cells are empty, only a few dozen rows can appear. When a row comes back, every day after it repeats in the same loop.

## Questions that lead there

1. Simulate two or three days by hand. What happens to the first and last cells after day one?
2. With eight cells, how many different rows can ever appear?
3. If the same row appears twice, what do you know about every day after the second time?
4. Once you know the loop, how many days do you still have to simulate?

## Traps

- **Simulating every day.** Ask: "How long does one day take, and how many days are there?" Let them run `billion-days`.
- **Shrinking n by fourteen.** Ask: "Does the row on day fourteen always match the row you started with?" Let them run `fourteen-days`.
- **Assuming a seven-day loop.** Ask: "Does every row come back after seven days?" Let them run `eight-days-edge`.

## Prerequisites

- Arrays and index arithmetic on neighbours.
- Using a map to remember what has been seen.
