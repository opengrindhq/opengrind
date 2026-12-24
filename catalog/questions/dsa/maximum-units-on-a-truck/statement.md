A warehouse has several types of boxes. `box_types[i]` is a pair `[count, units]`: there are `count` boxes of type `i`, and each of them holds `units` units.

A truck can carry at most `truck_size` boxes. You choose how many boxes of each type to load. You can only load whole boxes, and the truck doesn't have to be full.

The picture below shows the first example.

<figure data-figure="question"></figure>

Return the most units the truck can carry.

## Constraints

- `1 <= box_types.length <= 1000`
- `1 <= count, units <= 1000`
- `1 <= truck_size <= 10^6`
