## Pattern

Match two lists to each other as cheaply as possible.

## Key insight

If two students cross paths, swapping their seats never makes the total worse. So the best pairing has no crossings, and that is exactly what you get when both lists are read in order.

## Questions that lead there

1. Does it matter which seat each student takes? Try two students and two seats on paper.
2. If the seats and students are lined up from left to right, which student belongs with the leftmost seat?
3. What happens to the total if two students cross over to each other's seats?
4. Can a student's nearest seat be taken by someone else? What does that mean for a plan that sends everyone to the nearest seat?
5. Once you have a pairing with no crossings, what is the one thing you have to do to both lists?

## Traps

- **Nearest seat for everyone.** Ask: "Can two students end up in the same seat?" Let them run `nearest-seat-trap`.
- **Trusting the input order.** Ask: "Why should the first student go with the first seat in the input?" Let them run `input-order-trap`.
- **Sorting only one list.** Ask: "If just the seats are in order, does the student list still line up?" Let them run `one-list-sorted`.
- **Forgetting the duplicates.** Ask: "What happens when several seats share one spot?" Let them run `shared-seat-spot`.

## Prerequisites

- Sorting a list of numbers.
- Absolute difference between two numbers.
