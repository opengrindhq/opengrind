## Pattern

A linear scan that decides each element from two fixed positions.

## Key insight

Only the elements at `i - k` and `i + k` can rule out the element at `i`. Their positions are known, so there is nothing to search for.

## Questions that lead there

1. Show `question`. Is the 8 at position 2 good? Which elements did you compare it with?
2. Is the 1 at position 3 good? What about the 9 at position 4?
3. Suppose you searched the whole array for the elements `k` places away. How many looks is that for 100 elements?
4. From position `i`, where exactly are those elements? So do you need the search?
5. What should happen when one of those positions is outside the array?
6. Can both be outside at once? Use the limit on `k`.
7. Show `walk`, then step through it. Before each step, ask whether the element at `i` will turn green or be crossed out.
8. At position 3, how many of the two comparisons fail? How many would be enough?
9. What if an element is equal to one it is compared with? Show `ties`, then step through it. Which elements are wrongly counted?
10. How many comparisons does each element take, and what does that make the cost?

## Traps

- **Letting ties through.** Ask: "Is 4 strictly bigger than 4?" Let them run `equal-neighbours-trap`, where `>=` returns 17, not 9.
- **Reading a negative position.** In Python it reads from the end of the array, with no error. Let them run `example-1`, which returns 21, not 26.
- **Skipping the ends.** A loop over only the middle leaves out every element that has one comparison. Let them run `example-1`, which returns 0.
- **Comparing with the elements right beside it.** That is only right when k is 1. Let them run `example-3`, which returns 13, not 10.
- **Counting the good elements.** The question asks for their sum. Let them run `example-3`, which returns 2, not 10.

## Prerequisites

- Arrays, positions counted from 0, and a loop over them.
- The difference between "strictly bigger" and "at least as big".
