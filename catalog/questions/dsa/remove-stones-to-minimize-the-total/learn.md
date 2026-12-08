## Pattern

Repeated choices where each choice is the best one available right now, and the chosen item changes afterward and may be chosen again. Keep the items in an order that makes the best one quick to find.

## Key insight

Each operation removes the most stones when it works on the largest pile, since halving a bigger pile removes more. Taking the largest pile every time is also the best overall choice, because removing a few more stones now never hurts the later choices. After a pile is halved, it goes back into the order at its new size, and it may be the next pick.

## Questions that lead there

1. Which pile gives back the most stones for one operation?
2. Does picking that pile now ever lose a better choice later?
3. After you halve a pile, does it still belong at the front of the order?
4. How would you keep the piles ordered so the biggest one is quick to take out and put back?
5. What happens once every pile holds one stone?

## Traps

- **Working through the piles in turn.** Ask what happens to the big pile when the small ones take their turns. Let them run `round-robin-trap`.
- **Rounding the wrong way.** Half of an odd number rounded down leaves a pile bigger than half of it. Let them run `odd-pile-trap`.

## Prerequisites

- A heap or a sorted structure, and the cost of taking out and putting back one item.
- Integer division and rounding down.
- Arguing that a locally best choice is also best overall.
