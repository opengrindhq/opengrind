## Pattern

A linked list with deletions run backwards. Undoing the inserts, last one first, gives each value its two nearest earlier values in constant time.

## Key insight

A new value hangs right under the deeper of two values already in the tree: its nearest smaller one and its nearest larger one. So its depth is one more than the larger of their depths.

## Questions that lead there

1. Show `question`. How many levels does this tree have, and which values are on the longest way down?
2. How would you get the depth by doing just what the statement says? Show `walk`, then step through it.
3. Which order of the values makes those walks longest? How many comparisons is that for 100,000 values?
4. We only need depths. When 3 arrives and the tree holds 5, 2, 4 and 1, which two values is it squeezed between?
5. Can those two sit in different branches? What value would the node where the branches part have?
6. So one is above the other. Which one does the new value hang under, and why is that side empty? Show `nearest-two`, then step through it.
7. What do you count when there is nothing smaller, or nothing larger, in the tree?
8. Now find the two neighbours fast. For the last value inserted, where are they on a line of all the values?
9. Once you have noted them, what can you do with that value? What is then true of the one before it? Show `take-out`, then step through it.
10. What must each value on the line remember, so that taking one out is a single step?

## Traps

- **Looking at the smaller neighbour only.** Ask which node the new value is really placed under. Let them run `later-neighbour`.
- **Taking the shallower of the two depths.** Ask which of the two still has an empty side facing the new value. Let them run `example-3`.
- **Using the values right beside it on the full line, x - 1 and x + 1, even when they come later.** Ask whether they are in the tree yet. Let them run `mixed-small`.
- **Counting links instead of levels.** The root has depth 1. Let them run `single-value`.
- **Walking every insert on a long chain.** It is correct but slow. Let them run `sorted-row`.

## Prerequisites

- How a value is inserted into a binary search tree.
- A doubly linked list, and how to take a node out of it.
