## Pattern

Digit DP: count the numbers in a whole block without listing them, then skip the block or step into it.

## Key insight

How many ways the remaining digits can finish depends only on how many are left and what they must add up to. So one small table gives the size of every block, and each lookup can pass millions of numbers.

## Questions that lead there

1. Show `question`. Which number is at place 5? What comes after 91?
2. How would you find the n-th one with no cleverness? Show `every-number`, then step through it.
3. The millionth answer has 14 digits. How many numbers would that check?
4. How many three-digit answers start with 1? What must the other two digits add up to?
5. May those two digits start with a zero? Why is that fine there, but not for the first digit?
6. You know how many one-digit strings reach each sum. How do you get the counts for two digits? Show `count-lengths`, then step through it.
7. We want number 47, and nine answers have two digits. Which number do we want among the three-digit ones?
8. We want number 38, and ten answers start with 1. Is ours one of them? What do we want now?
9. We want number 4, and six answers start with 5. What does that tell you? Show `skip-blocks`, then step through it.
10. What if the block holds exactly as many numbers as our place?

## Traps

- **Letting the first digit be zero.** Ask: "Is 019 a new number, or one we already counted?" Let them run `leading-zero-trap`.
- **Skipping a block that ends on the answer.** Ask: "Nine numbers have two digits, and you want the ninth. Do you skip them?" Let them run `last-two-digit`.
- **Forgetting to take the skipped block off the place.** Ask: "Ten numbers went by. Which one do you want now?" Let them run `example-3`.
- **Holding the answer in a JavaScript number.** It keeps only about 16 digits exactly, and the answer can have 19. Let them run `max-n`.

## Prerequisites

- Adding up the digits of a number.
- Filling a table where each row comes from the row above.
- Place value: the first digit decides the order of two numbers of the same length.
