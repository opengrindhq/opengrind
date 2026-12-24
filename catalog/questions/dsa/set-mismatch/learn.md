## Pattern

Count how often each number appears, in an array indexed by the number itself, then read off the counts that aren't 1.

## Key insight

The numbers run from 1 to n, so each one can be the position of its own counter. After one pass, a count of 2 is the repeated number and a count of 0 is the missing one.

## Questions that lead there

1. Show `question`. If the list were correct, how many times would each number from 1 to n appear?
2. The repeated number is in the list to be seen. How would you find one that isn't there?
3. Scan the list once for each number from 1 to n. How many looks is that for 10,000 numbers?
4. Each scan passes over every number to find one. What could you write down so that a single pass is enough?
5. When you read a 3, how do you find the counter for 3 without searching?
6. Show `fill`, then step through it. What does a count of 2 tell you?
7. The list has four numbers and there are four counts. If one count is 2, what must have happened to another?
8. Show `read`, then step through it. What do you do for each of the three counts?
9. Which numbers does the second loop have to check? Can it stop at n − 1?
10. How long must the array be, so that number n has a slot?

## Traps

- **Taking the first gap after sorting.** Ask: "What does a repeated number do to the positions of the numbers after it?" Let them run `dup-first`.
- **Stopping one short of the largest number.** Ask: "Can the largest number be the missing one?" Let them run `missing-top`.
- **Returning the missing number first.** Ask: "Which of the two does the question want first?" Let them run `example-1`.

## Prerequisites

- Arrays and reading a slot by its index.
- A single loop over a list.
