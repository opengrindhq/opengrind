## Scan the chairs for the first free one

Keep one entry per chair: the time the friend sitting there leaves. Handle the friends in arrival order. For each one, walk the chairs from 0 and sit in the first chair whose friend has already left. If every chair is still taken, open a new one at the end.

This follows the rule exactly, so it is correct, but the walk repeats for every friend, so the work grows with the square of the number of friends when most of them overlap. O(n × c) time, where c is the number of chairs, and O(c) space. Treat it as the first answer to improve.

## Two heaps: empty chairs and seated friends

Walk the friends in arrival order and keep two min-heaps. One holds the numbers of empty chairs. The other holds the seated friends as (leaving time, chair) pairs, earliest leaving first.

Before each arrival, move every friend who has left into the empty heap. A leaving time equal to the arrival time counts as gone. Then take the smallest empty chair, or open a new one if the empty heap is empty. Record the chair if this friend is the target.

Take the second example, `times = [[2, 7], [1, 3], [4, 5], [5, 8]]`, target 3. Arrivals in order are friends 1, 0, 2, 3.

| Arrives at | Freed before arriving | Smallest empty chair | Seated after |
|---|---|---|---|
| 1 (friend 1) | none | none, open chair 0 | chair 0 until 3 |
| 2 (friend 0) | none | none, open chair 1 | chairs 0 until 3, 1 until 7 |
| 4 (friend 2) | chair 0 (left at 3) | 0 | chair 0 until 5, chair 1 until 7 |
| 5 (friend 3) | chair 0 (left at 5) | 0 | chair 0 until 8, chair 1 until 7 |

Friend 3 sits on chair 0. Each friend costs O(log n) for the heap moves, so the total is O(n log n) time and O(n) space.
