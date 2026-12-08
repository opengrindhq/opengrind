## Pattern

Count first, then cut. A fixed count gives every part its size before the list is touched.

## Key insight

The sizes depend only on the length and k. Every part gets the even share, and the first remainder parts get one extra node. Once the sizes are known, a single walk along the list cuts each part in turn.

## Questions that lead there

1. How many nodes does each part hold if the list divides evenly? What if it does not?
2. Which parts can take the extra nodes, given that earlier parts may not be shorter than later ones?
3. What does a part look like when the list has already run out?
4. Can you learn every size before you start cutting? What do you need to know to do that?
5. Once you know a part's size, what is the one thing you must do to the list to finish that part?

## Traps

- **Rounding the share up.** Ask what the last part holds after the first few are cut. Let them run `uneven-ceil-trap`.
- **Giving the leftovers to the last part.** Ask whether the earlier parts may be shorter than the later ones. Let them run `remainder-first`.
- **Dropping empty parts.** Ask how many parts the statement says to return. Let them run `more-parts-than-nodes`.

## Prerequisites

- Singly linked lists and walking them with a pointer.
- Integer division and remainders.
