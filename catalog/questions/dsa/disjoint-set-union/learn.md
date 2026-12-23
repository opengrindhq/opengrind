## Pattern

Keep each set as a tree of parent links. Its root stands for the set, and two elements are together when they climb to the same root.

## Key insight

A union has to move a whole set, but it only has to change one link: the root's. Everything under that root moves with it. Putting the smaller tree under the larger keeps climbs short, and every climb shortens the path for the next one.

## Questions that lead there

1. Show `question`. What do you have to remember about each element to answer a find?
2. Suppose each element holds a label that names its set. What does a find read, and what does a union read? Show `relabel`, then step through it.
3. How many label reads is that for 10,000 elements and 9,999 unions?
4. What if an element held a link to another element of its set, and not the name itself? Where should the links end?
5. To join two sets, which link should change? Show `lost-link`, then step through it. Why was 1 left behind?
6. Which root should go under the other, and why does it matter for later climbs?
7. Show `forest`, then step through it. How many arrows does each union add, and when does a rank go up?
8. A climb has just passed several elements with the same root. What could it change on the way, to help the next climb?
9. Show `climb`, then step through it. Why does the second find take one jump?

## Traps

- **Comparing direct parents.** Ask: "Are 1 and 3 together, if 1 points at 0, 3 points at 2, and 2 points at 0?" Let them run `direct-parent-trap`.
- **Moving the element, not its root.** Ask: "When you point 0 at 2, what happens to its link to 1?" Let them run `overwritten-link-trap`.
- **Climbing once instead of looping.** Ask how many links a climb can have. Let them run `deep-climb`.

## Prerequisites

- Lists read by position, where a value is itself a position.
- A loop that follows links until it reaches an end.
