## Pattern

A hash map from each distinct point to its number of copies, and one known corner that fixes the rest of the square.

## Key insight

The query is one corner. Once you pick the corner across from it, the other two corners have only one place each. So try each stored point as that corner, look up the other two, and multiply the copies.

## Questions that lead there

1. Show `question`. Find one square by eye. Which stored points does it use?
2. Say the query is `(3, 3)` and the corner across from it is `(5, 5)`. Where are the other two corners? Did you have any choice?
3. Could `(6, 4)` be the corner across from the query? What must be true of its distance to the side and its distance up?
4. How would you count the squares with only a list of points? Show `scan`, then step through it.
5. The point `(5, 5)` is in the list twice. What did the second copy make us do again?
6. What is the only thing you ever ask about a corner? What could you store so that the answer is one step away?
7. Show `counts`, then step through it. Why do the three counts multiply, and not add?
8. What does the product come to when one corner isn't stored?
9. Why can no square be counted twice?

## Traps

- **Keeping each point once.** Ask how many points are stored after the same one is added twice. Let them run `duplicates-corners`.
- **A square with no area.** Ask how far the query is from a stored copy of itself, to the side and up. Let them run `trap-query-on-point`.
- **Accepting any rectangle.** Ask whether four corners that match are enough. Let them run `no-answer-rectangle`.

## Prerequisites

- Hash maps, with a pair of numbers as the key.
- Points on a plane, and the distance between two along each axis.
- A class that keeps its state from one call to the next.
