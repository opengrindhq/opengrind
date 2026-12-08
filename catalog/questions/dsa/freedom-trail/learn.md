## Pattern

A path through choices, where each choice leads to a smaller problem that depends only on the choice made. Work from the end of the word, so each step is a lookup.

## Key insight

The cost of spelling the rest of the word depends only on the next letter and where the pointer is. So if you know, for each dial position, the cheapest way to spell the rest, you can find the cheapest way to spell one more letter. Each letter can be reached from many copies on the dial, and you take the cheapest copy.

## Questions that lead there

1. Which part of the cost depends on the choices you made earlier? Which part doesn't?
2. If you knew the cheapest way to spell the rest of the word from every dial position, how would you pick the next letter's copy?
3. Why must you look at the cost of the rest, not just the cost of the next move?
4. A dial position has a circular distance to every other position. Which direction should a move take?
5. How many table cells are there, and how much work does each one take?

## Traps

- **Taking the nearest copy.** When two copies are equally near, the one you pick changes what comes next. Let them run `greedy-trap`.
- **Turning one way only.** A letter just behind the pointer is close in the other direction. Let them run `one-way-trap`.

## Prerequisites

- Circular distance on a ring: the shorter of going forward and going back.
- Filling a table from the end of a sequence, so each row only needs the row after it.
- Taking a minimum over several options that all lead to smaller problems.
