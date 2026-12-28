## Pattern

A greedy build, digit by digit: settle the first digit, then push the rest of the sum as far right as it will go.

## Key insight

For numbers of the same length, the leftmost difference decides. So keep the left digits small. The first digit only has to cover what the others can't, and at least 1. Everything else goes to the right end, up to 9 in each position.

## Questions that lead there

1. Show `question`. All three numbers have the right sum. What makes the last one the smallest?
2. How would you find the smallest with no cleverness at all? Show `count-up`, then step through it.
3. How many numbers is that for 20 digits? For 5,000?
4. Take three digits that add up to 20. What is the most the last two can add?
5. Can the first digit be 1, then? Show `first-digit`, then step through it.
6. Why not take 3 as the first digit?
7. Now six digits that add up to 30. How small can the first digit be?
8. There are 29 left to place. Which position should get as much as possible, and why? Show `fill`, then step through it.
9. What if a digit on the right took less than it could? Where would the rest have to go?
10. What goes wrong if you fill the first digit like the others? Show `zero-front`, then step through it.
11. For which k is there no answer at all?

## Traps

- **A zero in front.** Ask: "Is that still a number with n digits?" Let them run `leading-zero-trap`.
- **Filling from the left.** That gives the largest number, not the smallest. Let them run `example-2`.
- **A first digit that is always 1.** Ask what the other digits would have to add up to. Let them run `example-1`.
- **No check for a sum that is too large.** Let them run `five-digits-too-big`.
- **Forgetting that 0 is not allowed for one digit.** Let them run `one-digit-zero`.

## Prerequisites

- Comparing two numbers of the same length digit by digit.
- One pass over a list, from right to left.
