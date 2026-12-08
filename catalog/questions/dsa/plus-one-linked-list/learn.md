## Pattern

Adding to a number that is stored from the front, where the change moves left through the digits.

## Key insight

The change moves left through nines and stops at the last digit that is not nine. A linked list cannot be walked backwards, so one pass has to remember the last node that is not nine.

## Questions that lead there

1. Which node takes the one, and which nodes become zero?
2. How can one pass remember the answer without going back?
3. What changes at the front when every digit is nine?
4. Why does a dummy node in front of the head help?

## Traps

- **Forgetting the one in front.** Ask how many nodes the answer has when every digit is nine. Let them run `all-nines-pair`.
- **Passing the change one place only.** Ask what happens when the node before the changed one is also nine. Let them run `carry-chain`.

## Prerequisites

- Walking a linked list from the head to the end.
- A dummy node, and why it removes special cases at the front.
- Place value in the decimal system.
