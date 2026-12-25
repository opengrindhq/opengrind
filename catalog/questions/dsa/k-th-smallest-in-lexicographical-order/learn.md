## Pattern

Count a whole group without listing it, then skip it or go into it. The groups here are the numbers that share their first digits, which are the branches of a prefix tree.

## Key insight

A number and every longer number that starts with it sit together in dictionary order. Their count is a few subtractions, one for each length. So a whole block can be passed in one step, and the walk goes into a block only when the answer is inside.

## Questions that lead there

1. Show `question`. Why does 10 come before 2? What comes right after 15?
2. From one number, how do you find the next in this order? What comes after 19 when n is 25?
3. Show `one-by-one`, then step through it. How many moves reach position k?
4. How many moves is that when k is a billion? Which of the numbers passed did we need to look at?
5. Where in the order are all the numbers that start with 1? Are they together?
6. How many numbers up to 25 start with 2, without listing them? Show `count-block`, then step through it.
7. You have 13 moves left and the block of 1 holds 11 numbers. Is the answer in that block? What are you left with?
8. You have 2 moves left and the block of 2 holds 7. Where is the answer now, and what is the next number? Show `skip-blocks`, then step through it.
9. What if the block is exactly as big as the moves left?
10. How many blocks can the walk count at each length, and how many lengths are there?

## Traps

- **Counting past n.** Ask: "When n is 13, does the block of 1 contain 15?" Let them run `uncapped-trap`.
- **Going into a block that exactly fits.** Ask: "The block holds 5 and 5 moves are left. Where do you land?" Let them run `uncapped-trap`.
- **Starting with k moves.** The number 1 is already at position 1. Let them run `two-numbers`.
- **Ordering by size.** Ask whether 10 comes before 2 in a dictionary. Let them run `ten-second`.

## Prerequisites

- How text is compared, one character at a time.
- Counting the numbers in a range from its two ends.
- Multiplying by ten to add a digit.
