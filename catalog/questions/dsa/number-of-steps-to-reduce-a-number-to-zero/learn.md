## Pattern

Simulate a rule that shrinks the value quickly. Simulation is enough when each step does a large part of the work.

## Key insight

Halving is what keeps the loop short. A number up to a million needs about forty steps, not a million.

## Questions that lead there

1. How many steps does 10 take? Walk the rule by hand.
2. How does the size of the number change after each halving?
3. What would a loop that only subtracts one cost for a million?
4. Can you find the count for a number without running the loop at all?
5. Does a number that is already zero need any steps?

## Traps

- **Adding a step for zero.** Ask: "Does zero need any steps?" Let them run `already-zero`.
- **Using the bit length as the answer.** Ask what an odd number like six costs. Let them run `bit-length-trap`.
- **Stopping at one.** Ask whether one still needs its last subtraction. Let them run `one`.

## Prerequisites

- Integer division and remainders.
- Simple loops.
