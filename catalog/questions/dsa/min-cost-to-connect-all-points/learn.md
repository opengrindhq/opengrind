## Pattern

Grow one connected group, and always add the cheapest link from the group to a point outside it.

## Key insight

The cheapest link from the group to any outside point is always safe to add. Every way of linking the group to the rest of the points has to use some link from the group outward, and this one is no dearer than any of them. Keep a table of the cheapest link for each point still outside, and update it when a point joins.

## Questions that lead there

1. If you linked every point straight to the first point, what would the total be? Is that the cheapest?
2. For one point still outside the group, what is its cheapest link to the group?
3. After you add a point to the group, which entries in your table can change?
4. Does the order you list the points in change the answer?

## Traps

- **Linking every point to the first one.** Ask: "Is the first point always in the middle?" Let them run `line-trap`.
- **Following the order of the list.** Ask: "Must neighbours in the list be neighbours on the plane?" Let them run `unordered-line`.

## Prerequisites

- Manhattan distance, which adds the horizontal and vertical gaps.
- A loop that fills a table, and picks its smallest entry on each pass.
- The idea of a tree: a set of links that reaches every point with no loop.
