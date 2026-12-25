## Pattern

Sort first, then a greedy walk: each value takes the nearest free spot, worked out from the last one taken.

## Key insight

Two values on one spot can't both stay, so one move is forced, and it doesn't matter which of them makes it. That lets us pick the order. From smallest to largest, the next free spot is the value itself or one more than the last spot taken, whichever is larger.

## Questions that lead there

1. Show `question`. Which values clash, and what is one move that helps?
2. Two values stand on the same spot. Can both stay? Does it matter which one moves?
3. The one that moves lands on another taken spot. What now?
4. Show `one-spot-up`, then step through it. What does each orange square cost?
5. Why can no other plan use fewer moves?
6. With 100,000 equal values, how many spots does the last one check?
7. If the order doesn't change the total, which order makes the free spot easy to find?
8. Going from smallest to largest, what is the only spot we need to remember?
9. Show `next-spot`, then step through it. When does a value stay, and when does it jump?
10. The 7 leaves spot 6 empty. Could a later value ever use it?

## Traps

- **Checking only for an equal neighbour.** Ask where the next value stands after the one before it has moved. Show the picture only-equal, then let them run `two-pairs-cascade`.
- **Charging one move per copy.** Ask how far the last of four equal values has to go. Let them run `pile-of-four`.
- **Walking without sorting.** Ask what happens to a small value that comes after a large one. Let them run `decreasing-run`.
- **Starting the last spot at 0.** Ask whether a value of 0 may stay where it is. Let them run `lone-zero`.

## Prerequisites

- Sorting a list and reading it in order.
- A set, to check whether a spot is already taken.
