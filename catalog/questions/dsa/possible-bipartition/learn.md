## Pattern

Two groups with a rule that pairs must be split: colour each person by a walk, and look for a clash.

## Key insight

Within a linked set of people, one choice decides everyone's group. Each dislike forces the two people into opposite groups. So a walk that flips the colour at each step either colours the whole set, or runs into a dislike between two people of the same colour.

## Questions that lead there

1. If two people dislike each other, what is true of their groups?
2. Suppose you put one person in group A. Which groups must the people they dislike be in?
3. How many choices do you really make for one linked set of people?
4. If you place people in label order, what can go wrong when a person is linked to someone not placed yet?
5. How can you find every linked set, including ones with no dislikes at all?

## Traps

- **Placing people in label order.** A later person can be squeezed between two groups that were picked too early. Let them run `greedy-trap`.
- **Only looking for triangles.** A ring of five people, each disliking the next, cannot be split either. Let them run `five-ring-trap`.
- **Walking from one person only.** Some people sit in a separate set of links, and a clash there is missed. Let them run `triangle-with-spare`.

## Prerequisites

- Graphs as lists of neighbours.
- Breadth-first walks over a graph.
- Keeping track of which nodes have been visited.
