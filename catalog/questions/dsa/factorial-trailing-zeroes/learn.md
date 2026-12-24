## Pattern

Count the factors that make the result, instead of building the huge product. Then count them a whole group at a time with division.

## Key insight

A zero at the end needs a 2 and a 5 together, and the 2s never run out first. So the answer is the number of 5s inside the numbers up to n. Each multiple of 5 holds one, each multiple of 25 holds another, and so on.

## Questions that lead there

1. Show `question`. What has to be inside a number for it to end in a zero?
2. 10 is 2 × 5. In the numbers from 1 to 30, which is harder to find, a 2 or a 5? Show `enough-twos` once they have answered.
3. So what do you need to count, and what can you ignore?
4. How would you count the 5s with no cleverness at all? Show `number-by-number`, then step through it.
5. How many 5s does 10 hold? How many does 25 hold? How many does 50 hold?
6. Four numbers out of five hold no 5. How many multiples of 5 are there up to 30, without listing them?
7. That gives each of them one 5. Which numbers still have a 5 you haven't counted, and how do you count those? Show `whole-groups`, then step through it.
8. When can you stop?

## Traps

- **Counting only the multiples of 5.** Ask: "How many 5s does 25 hold?" Let them run `trap-twenty-five`.
- **Stopping at the second power.** Ask: "What about 125? How many 5s does it hold?" Let them run `trap-one-twenty-five`.
- **Stopping one pass early,** when the power equals n. Ask: "With n equal to 25, is 25 itself in the product?" Let them run `trap-twenty-five`.
- **Multiplying out the factorial.** In C++ or Java, a 64-bit integer is too small from 21 on, so the last digits are wrong. Let them run `example-1` that way.

## Prerequisites

- Whole-number division and remainders.
- Prime factors of a number.
