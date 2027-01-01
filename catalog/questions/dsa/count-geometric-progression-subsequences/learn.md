## Pattern

Fix the middle of a triple, and keep a running count of the values on each side of it in two hash maps.

## Key insight

The middle value decides both others: the first is the middle divided by the ratio, the last is the middle times the ratio. So each middle needs only two numbers, how many firsts came before it and how many lasts are still to come, multiplied together.

## Questions that lead there

1. Show `question`. Which positions make a triple here? Ask for one, and check its two multiplications.
2. How many choices of three positions are there for 10,000 numbers?
3. Suppose I tell you only the middle value. What can you say about the first and the last? Would knowing only the first help as much?
4. Show `one-middle` up to the middle and its matches. How many triples have this middle? Let them answer, then show the grid.
5. Why do we multiply, and not add?
6. Show `scan-sides`, then step through it. What happens when one side has no match?
7. How many numbers does each middle read? What do we keep from all that reading?
8. When the middle moves one place right, which numbers change sides?
9. So what could we keep, instead of scanning again? Show `two-counts`, then step through it.
10. In `two-counts`, what happens at the 5? Why does it still join the left side?
11. With ratio 1, all three values are equal. What must happen to the middle number before we look anything up?

## Traps

- **Adding the two counts.** Ask: "Two firsts and two lasts. Write out the triples. How many?" Let them run `example-4`, where adding returns 14.
- **Leaving the middle in the right side.** With ratio 1 it is counted as its own last. Let them run `example-2`: removing it only after the lookup returns 10, never removing it returns 24.
- **Rounding the division.** 5 / 2 is not 2. Let them run `odd-middle-trap`.
- **Counting values and forgetting order.** One count of the whole array, used for both sides, accepts a first that comes after the middle. Let them run `example-1`, where that returns 3, or `falling-powers`.
- **No modulo.** Let them run `equal-row`.

## Prerequisites

- A hash map that counts how often each value appears.
- The remainder operator, and why a large product needs 64 bits in C++ and Java.
