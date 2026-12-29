A warehouse is a row of rooms with one entrance, called the mouth, in front of room 0. Room `j` is `warehouse[j]` high, and box `i` is `boxes[i]` high.

Boxes are pushed in from the mouth, one at a time. A box can enter or pass a room only if it is no taller than that room. So to stop in room `j`, a box must be no taller than any room from room 0 to room `j`.

Each room holds at most one box. You choose the order of the boxes and the room where each one stops. A box cannot be pushed past a stored box. Some boxes may be left outside, and some rooms may stay empty.

Return the largest number of boxes that can be stored.

The picture below shows the first example from the side.

<figure data-figure="question"></figure>

## Constraints

- `1 <= boxes.length <= 10^5`
- `1 <= warehouse.length <= 10^5`
- `1 <= boxes[i], warehouse[i] <= 10^9`
- Heights may repeat, and neither list is in any special order.
