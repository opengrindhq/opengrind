## Pattern

Number theory on the last digit: work out which totals a fixed count of numbers can make, then find the smallest count that makes yours.

## Key insight

Numbers that end in `k` differ from each other by tens. So `count` of them always give a total with the same last digit, that of `count × k`. They can make their smallest total and every total some tens above it. A count works when the last digit matches `num` and the smallest total is at most `num`. The last digits repeat after ten counts, so ten checks are enough.

## Questions that lead there

1. Show `question`. Can you find any way to make 30?
2. How would you find the fewest with no shortcut? Show `table`, then step through it up to 30. Why does it miss nothing?
3. Step to the last stage of `table`. What do you see when you read down a column?
4. Show the first stage of `two-numbers`. What happens to the total when one of the numbers grows to the next one that ends in 4?
5. Step through the rest of `two-numbers`. Which totals can two numbers never make?
6. So what two things must hold for a count to make `num`?
7. Show `five-reach`, then step through it. Why is the first count that passes the answer?
8. Can you stop after some count, even when nothing has worked? Show `none-reach`, then step through it.
9. What is the smallest number that ends in 0, and what should `num = 0` return?

## Traps

- **Taking the largest number that fits.** Ask what the 2 left from 49 can be made of. Show the picture largest-first, then step through it. Let them run `seven-copies`.
- **Checking only the smallest total.** Ask whether one number that ends in 6 can be 2468. Let them run `digit-trap`.
- **Checking only the last digit.** Ask whether three numbers that end in 9 can add up to 7. Show the picture none-reach and step to count 3. Let them run `example-3`.
- **Forgetting that the total can be 0.** Ask how many numbers the empty set holds, and what it adds up to. Without its own check, the loop returns -1. Let them run `zero-zero`.

## Prerequisites

- The last digit of a number is its remainder after dividing by 10.
- The last digit of a sum depends only on the last digits of the numbers added.
