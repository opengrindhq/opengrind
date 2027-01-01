## Pattern

One pass over an array, checking each element on its own and counting the ones that pass.

## Key insight

Whether an element counts depends only on that element and k. So one comparison settles it, in any order, and a single total is all we need to keep.

## Questions that lead there

1. Show `question`. Which of these elements count? What about the 4?
2. The ones we want are spread over the array. What could we do to bring them together?
3. In a sorted copy, where do the elements greater than k sit? Where would you start counting, and when can you stop? Show `count-back`, then step through it.
4. What did the sorting cost, in time and in space?
5. To decide whether one element counts, do you need to know any other element? So did we need the sorting?
6. What is the least you have to remember while going over the array? Show `one-pass`, then step through it.
7. The array is not sorted now. Can you stop at the first element that is not greater?
8. What changes if we write at least k by mistake? Show `equal-counted`, then step through it.
9. What does the total hold at the end if no element is greater than k?

## Traps

- **Counting elements equal to k.** Ask: "Is 4 strictly greater than 4?" Let them run `equal-to-k-trap`.
- **Stopping at the first element that is not greater.** That is safe only in the sorted copy. Ask what comes after the first 4. Let them run `mixed-order`.
- **Counting each value once.** Ask whether two 9s add one or two to the total. Let them run `example-1`.

## Prerequisites

- Looping over an array.
- The difference between greater than and at least.
- For the first approach, sorting an array.
