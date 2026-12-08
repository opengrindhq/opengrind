You have a row of warehouse rooms and a set of boxes. The warehouse has one entrance, called the mouth, in front of room 0. Room `j` is `warehouse[j]` high, and box `i` is `boxes[i]` high.

Boxes are pushed in from the mouth one at a time and travel deeper through the rooms. A box can only pass a room that is at least as tall as the box, so a box can stop in room `j` only if it is no taller than every room from the mouth up to and including room `j`. Each room holds at most one box, and boxes cannot be stacked.

You may choose the order in which the boxes are pushed in, and you may choose where each box stops. You don't have to use every box or every room.

Return the most boxes that can be stored in the warehouse.

## Constraints

- `1 <= boxes.length <= 10^5`
- `1 <= warehouse.length <= 10^5`
- `1 <= boxes[i], warehouse[i] <= 10^9`
