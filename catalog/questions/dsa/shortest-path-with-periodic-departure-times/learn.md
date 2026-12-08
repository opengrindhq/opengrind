## Pattern

A shortest-path search where the cost of a road depends on the time you arrive, because you may have to wait at the junction before leaving.

## Key insight

Arriving earlier at a junction never makes you arrive later further on. The next departure is the first multiple of the period at or after your arrival, and that is monotone in the arrival time. So the first time a junction is settled is its final answer, and a standard search by earliest time works.

## Questions that lead there

1. If you ignore the periods, what algorithm finds the quickest route? What is the cost of each road then?
2. When the vehicle reaches a junction at some time, when can it actually leave?
3. Does arriving earlier ever leave you later than arriving later would?
4. So which junction should you finish first, if you always want the earliest arrival?
5. How do you find the next multiple of a period at or after a given time?

## Traps

- **Waiting when already on a multiple.** A vehicle that arrives exactly on a multiple leaves at once. Let them run `exact-green-trap`.
- **Ignoring the waits.** Ask what the clock says when the vehicle reaches a junction in the middle of its period. Let them run `wait-trap`.
- **Fewest roads.** Ask whether the route with the fewest roads is always the quickest in time. Let them run `fewest-roads-trap`.
- **Same junction.** When the source is the destination, the answer is 0. Let them run `same-junction`.

## Prerequisites

- Dijkstra's idea of settling the closest vertex first, with a priority queue.
- Integer division, and rounding up to a multiple.
