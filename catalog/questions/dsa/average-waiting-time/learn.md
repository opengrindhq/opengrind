## Pattern

One pass that carries a single running clock from one item to the next.

## Key insight

Each dish can only start once the one before it is finished. So the whole queue is summed up by one number, the time the cook is next free. Each customer changes that number once.

## Questions that lead there

1. How long does the first customer wait?
2. A second customer orders while the first is still cooking. When does their dish start?
3. What does the cook need to remember after each dish?
4. How does that one number change when a dish is done?
5. If the average does not come out as a whole number, what should you do about the division?

## Traps

- **Ignoring the queue.** Ask: "Can the second customer start the moment they order?" Let them run `queued-behind`.
- **Dividing whole numbers.** Ask what the average is when the total does not split evenly. Let them run `thirds-average`.
- **Large totals.** Ask how big the sum of waits can get with 100,000 customers. Let them run `large-burst`.

## Prerequisites

- Loops over a list of pairs.
- The max of two numbers, and running totals.
- Floating-point division.
