## Pattern

One walk over a linked list, putting a node into each gap, with Euclid's algorithm working out each value.

## Key insight

Cut the smaller number off the larger one as often as it fits. The smaller number and what is left have the same common divisors as the pair you started with.

## Questions that lead there

1. Show `question`. How many new nodes does a list of three nodes get? What does each one hold?
2. You have a new node to put between 9 and 6. Which link do you set first, and what goes wrong in the other order?
3. After that, which node do you go to next? Show `fill-gaps`, then step through it.
4. How would you find the number with no cleverness? Where can you start counting, and in which direction? Show `every-piece`, then step through it.
5. How many tries could one pair take if the values were near a billion?
6. Take 9 and 6 as rods, and cut the 6 off the 9. Must a piece that fills both rods also fill the 3 that is left?
7. And the other way: does a piece that fills 6 and 3 always fill 9?
8. So which smaller pair can you solve instead, and when do you stop? Show `cut-down`, then step through it.
9. In the last pair, the 6 comes before the 10. What does the first cut do?

## Traps

- **Stopping after one cut.** Ask whether the number left over divides both values. Let them run `euclid-trap`.
- **Using the smaller value.** Ask whether the smaller value always divides the larger one. Let them run `two-nodes`.
- **Moving onto the new node.** Ask which pair comes next, and what it needs. Let them run `example-3`: the walk never ends.

## Prerequisites

- Walking a linked list and changing its links.
- The remainder of a division.
