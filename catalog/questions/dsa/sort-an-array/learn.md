## Pattern

Heap sort: keep the list as a max-heap inside itself, so the largest value left is always on top. Move it to the end and repair the heap, again and again.

## Key insight

After the top leaves, only one value is out of place: the one that took its spot. Repairing that follows one path down the tree, which is O(log n) steps, not a new scan of every value.

## Questions that lead there

1. Show `question`. How would you sort these by hand, one value at a time?
2. Show `slide-in`, then step through it. At the last step, how many values had to move for one small one?
3. If 50,000 values start in reverse order, roughly how many moves is that?
4. Work from the other end. Which value belongs in the last position? And in the one before it?
5. Finding the largest by scanning takes n steps each time. What did the first scan learn that the second one throws away?
6. Show `list-as-tree` up to the tree. Where in the row are the children of position 1?
7. If every parent were at least as large as its children, where would the largest value be? Show the red parents.
8. Show `heap-run` and step until 9 is on top. Why start at the last parent and not at the top?
9. When 3 and 9 swap, why must it be the larger child that moves up?
10. The top is the largest. Where does it go, and what takes its place? Step once more.
11. Which values had to move in that repair? Which branch did nobody touch?
12. Step to the end. What does one repair cost, and how many repairs are there?

## Traps

- **Sifting past the end.** The repair must stop before the finished values, or it pulls them back in. Let them run `two-swapped`.
- **Building from the top down.** The parts below aren't right yet, so a large value can get stuck. Let them run `example-4`, where 9 and 8 come out the wrong way round.
- **Counting from zero.** A count for each value from 0 up has no slot for a negative one. Ask where minus seven goes. Let them run `negatives-trap`.
- **Losing copies.** A set drops repeats. Ask how long the output should be. Let them run `duplicates-trap`.

## Prerequisites

- Arrays, and swapping two positions.
- A binary tree: parent, child and level.
- Why a tree of `n` values, filled level by level, has about log₂ n levels.
