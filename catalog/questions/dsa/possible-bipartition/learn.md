## Pattern

Two-colouring with breadth-first search: colour one person, let each dislike force the next colour, and stop at a dislike whose two people match.

## Key insight

Once one person has a group, the dislikes force every other group in their linked set. So there is nothing to guess, and one dislike inside a group proves that no split works.

## Questions that lead there

1. Show `question`. If two people dislike each other, what is true of their groups?
2. How would you find a split with no cleverness at all? Show `every-split`, then step through it.
3. How many splits do 2,000 people have?
4. What if you place people once each, in number order? Show `label-order`, and step to person 3. What was that choice based on?
5. Step on to person 4. What went wrong, and who should have been placed before person 3?
6. Put one person in group 0. Where must the people they dislike go? And the people those dislike?
7. So how many real choices does one linked set have? Show `walk`, and step through the first two dislikes.
8. Person 4 can be reached from person 2 and from person 3. What has to be true when the second path gets there? Step on to that dislike.
9. The queue is empty, but two people have no group. What now? Step to the second set.
10. What if two paths disagree about a person? Show `clash`, then step to the red line.
11. Would starting with the other group have saved it?
12. How many times is each dislike checked?

## Traps

- **Placing people in number order.** Ask: "Who does person 3 dislike, and do they have a group yet?" Let them run `greedy-trap`.
- **Only looking for triangles.** Ask: "Can five people in a ring be split, if each dislikes the next?" Let them run `five-ring-trap`.
- **Walking from one person only.** Ask: "What does a walk from person 1 see if person 1 dislikes nobody?" Let them run `triangle-with-spare`.
- **Skipping people who already have a colour.** Ask: "Which dislike closes the triangle, and when is it checked?" Let them run `example-2`.

## Prerequisites

- Breadth-first search with a queue.
- A graph stored as each node's list of neighbours.
