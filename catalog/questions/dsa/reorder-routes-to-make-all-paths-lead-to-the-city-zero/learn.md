## Pattern

A map of places joined by one-way roads, where each place has to reach a central place. The walk outward from the centre visits every place once, and each road's direction tells you whether it helps.

## Key insight

Walking outward from the capital, each road is either pointing the same way as the walk, so it needs turning around, or pointing back at the capital, so it is already right. One walk that counts the first kind is enough.

## Questions that lead there

1. Imagine every road can be used both ways. How would you visit every city from city 0?
2. When you cross a road on that walk, is it pointing with you or against you?
3. Which of those two cases needs a change?
4. Does a road that points toward the capital ever block the walk?
5. If a road leads into city 0 directly, is that the only case that matters?
6. How many times does the walk touch each road?

## Traps

- **Following only the arrows.** Ask: "What does the walk see when the first road points into the capital?" Let them run `trap-chain`.
- **Counting roads that don't end at the capital.** Ask: "Is a road from 2 to 1 right, when city 1 is one step from the capital?" Let them run `trap-inbound`.

## Prerequisites

- Graphs as adjacency lists.
- Breadth-first or depth-first walks, with a seen list.
- Keeping a running total while walking.
