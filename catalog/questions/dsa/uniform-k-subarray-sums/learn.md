## Pattern

Split the positions into groups that can't affect each other, then count values in each group. Here a group is a residue class: the positions with the same remainder when divided by k.

## Key insight

Slide a window by one and only two elements differ: the one that leaves and the one that comes in. Equal sums force them to be equal. So elements k places apart must match, and each group keeps its most common value.

## Questions that lead there

1. Show `question`. What has to be the same at the end, and what are we counting?
2. If you change one element, how many windows does it touch?
3. Show `slide` with only the first window. Slide it by one. Which elements are in both windows?
4. So when are the two sums equal? Show the next window.
5. That ties an element to the one k places later. What is that one tied to? Show the last row of `slide`.
6. Write the list in rows of k. Where do the tied elements sit? Show the start of `columns`.
7. A column must hold one value, and any value is allowed. Which one costs the fewest changes? Step through `columns`.
8. What if two values tie in a column?
9. Do two columns have to hold the same value? Step through `one-value`.
10. Once every column holds one value, why does every window have the same sum?

## Traps

- **One value for the whole list.** Ask: "Do neighbours have to be equal, or only elements k places apart?" Let them run `shared-value-trap`.
- **Cutting the list into blocks of k and counting inside each block.** A block is a row, and the elements that must match are in a column. Let them run `repeats-mixed`.
- **Taking every column to be full.** The last row can be short, so columns can differ in length. Counting changes as rows times k minus kept goes wrong on `one-outlier`.
- **Comparing each element only with the one k places before it.** Counting the mismatches charges twice for one odd element in the middle of a column. Let them run `example-4`.

## Prerequisites

- Counting values with a hash map.
- Remainders, and stepping through a list k places at a time.
