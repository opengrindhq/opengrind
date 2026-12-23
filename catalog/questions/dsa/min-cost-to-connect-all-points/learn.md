## Pattern

Grow one connected group, and always add the cheapest link from the group to a point outside it. This is Prim's algorithm for a minimum spanning tree.

## Key insight

The cheapest link out of the group is always safe. Any full plan leaves the group somewhere, and swapping in the cheapest way out never makes that plan dearer.

## Questions that lead there

1. Show `question`. How many joins do you need to connect five points with no loop?
2. What if you join each point to the next one in the list? Show `list-order`, then step through it.
3. Call the first point the group. Must some join leave the group? Which one would you try?
4. Show `swap` up to the full plan. This plan skips the cheapest way out. What happens when you add it?
5. Now there is a loop. Which line can go, and what happens to the total? Show the line to drop.
6. How would you find the cheapest way out again, after a point joins? What does measuring every pair cost?
7. For one point outside, which of its links do you need to remember?
8. A new point joins. Which entries can change, and can one ever go up? Show `grow`, then step through it.
9. Why does `[1, 1]` keep its link to `[3, 4]` while two other points join?

## Traps

- **Following the order of the list.** Ask: "Must neighbours in the list be neighbours on the plane?" Let them run `unordered-line`.
- **Linking every point to the first one.** Ask: "Could a point join through a nearer one?" Let them run `line-trap`.
- **Taking the shortest joins overall, without checking for a loop.** Ask: "Do the four shortest joins reach every point?" Let them run `cluster-and-outlier`.

## Prerequisites

- Manhattan distance: the gap across plus the gap up.
- A loop that fills a table and picks its smallest entry.
- The idea of a tree: joins that reach every point with no loop.
