A warehouse has several types of boxes. Type `i` has `box_types[i][0]` boxes in stock, and each box of that type holds `box_types[i][1]` units.

A truck can carry at most `truck_size` boxes in total. You may load any number of boxes from each type, as long as the total number of boxes stays within that limit and no type gives you more boxes than it has.

Return the most units the truck can carry.

## Constraints

- `1 <= box_types.length <= 1000`
- `1 <= box_types[i][0], box_types[i][1] <= 1000`
- `1 <= truck_size <= 10^6`
