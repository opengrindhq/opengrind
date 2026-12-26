## Pattern

Dynamic programming over sorted items: the best answer that ends with each item builds on the best answer of an earlier one.

## Key insight

A box type is really three items, one for each way it can lie. Each item has its own base and its own height. The tallest stack with an item on top is that item's height plus the tallest stack whose top item can hold it.

## Questions that lead there

1. Show `question`. How tall is box 0? Does that depend on how it lies?
2. How many different ways can one box lie? What are the base and the height each time?
3. Show `three-ways`, then step through it. Before each step, ask for the three items. Box 1 has two equal sides: what happens to its items?
4. When can one base go on another? Does an equal side count?
5. Can the same item appear twice in one stack? Can the same box type, turned another way?
6. With no cleverness, how would you find the tallest stack? How many sets of items is that?
7. Say this item is on top. What do you need to know about the stack under it?
8. What order puts every item that can hold this one before it?
9. Show `tallest-ending`, then step through it. Before each step, ask which items can hold the purple one, and which of their columns is tallest.
10. Once every item has its column, where is the answer?

## Traps

- **Never turning a box.** Ask: could this box stand another way? Let them run `lone-box`.
- **Laying every box on its largest base.** Ask whether the largest base always gives the tallest stack. Show flat-only and step through it. Let them run `square-stand`.
- **Letting equal sides stack.** Ask whether a cube can hold a copy of itself. Let them run `example-2`.
- **Comparing the base sides in the order they came.** Ask which side of one base to compare with which side of the other. Let them run `turned-base`.
- **Taking the smallest bases first.** Ask whether every stack an item needs is ready when it needs it. Let them run `lone-box`.
- **Returning the last column.** Ask whether the smallest base is always on top of the tallest stack. Let them run `example-3`.

## Prerequisites

- Sorting a list of pairs or triples.
- Nested loops over a list, looking back at earlier items.
- Keeping an answer for each item, so later items can reuse it.
