## Pattern

Find the smallest and the largest number. Then walk the list and return the first number strictly between them.

## Key insight

If anything is smaller than a number, the smallest number is. If anything is larger, the largest is. So a number is a right answer exactly when it is strictly between those two, and its position in the list does not matter.

## Questions that lead there

1. Show `question`. Pick one number. What must the list hold for you to be allowed to return it?
2. How would you check that in the plainest way, and what does it cost? How many numbers can fail before one passes?
3. If a number has something smaller than it, which number is sure to be smaller too? And on the larger side?
4. So what do you need to know before you test any number?
5. Show `between`, then step through it. Why does a bar that ends on a line get a cross?
6. Why can a bar never end outside the two lines?
7. What if the list has two numbers, or one? Show `nothing-between`, then step through it.
8. Show `ends-dropped`, then step through it. What did this idea never compare?
9. Show `middle-pick`, then step through it. From how many numbers on is the sorted middle right?
10. What does our walk cost in time, and in space?
11. Take any three numbers from the list. What can you say about the one that is neither the smallest nor the largest of the three, before you read the rest?

## Traps

- **Dropping the first and the last number.** Ask whether the smallest number has to be at an end of the list. Let them run `min-inside-trap`.
- **Returning the middle after sorting.** Ask what the middle of two numbers is. Let them run `pair-trap`.
- **Writing `<=` in place of `<`.** Ask whether a number is smaller than itself. Let them run `example-2`.
- **Giving up inside the loop.** Ask what one failed number says about the rest. Let them run `min-inside-trap`.

## Prerequisites

- Walking a list once.
- Finding the smallest and the largest number of a list.
- The difference between `<` and `<=`.
