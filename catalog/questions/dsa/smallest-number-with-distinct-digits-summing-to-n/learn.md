## Pattern

Greedy: take the largest digits first, and write each new one in front.

## Key insight

A number with fewer digits is smaller, and then the front digit decides. Large digits at the end cover the most of the total, so fewer are needed and the least is left for the front. One pass from 9 down to 1 finds the answer.

## Questions that lead there

1. Show `question`. The blue digits make 28. What other numbers have digits that add up to 10?
2. Which digits can you use, and how often? So what is the largest total any number can reach?
3. Once you have chosen a set of digits, in what order should you write them?
4. Each digit is used or not used. How many sets is that? Could you try them all?
5. Show `same-total`, the first stage. Which column holds the smallest number, and why?
6. Show the next stage. What happens to the front digit when the last digit grows?
7. So which digit would you like at the end of the number?
8. Now the total is 20. Show `largest-first`, then step through it. Why is 7 skipped, and can it ever come back?
9. When a digit is too large and something is still left, why does one more digit always finish the total?
10. What should happen for a total of 50? Show `digits-run-out`, then step through it.
11. What if you write the digits in the order you take them? Show `order-taken`, then step through it.

## Traps

- **Writing the digits in the order taken.** Ask which place in a number costs the most. Let them run `eleven`: the slip gives 92, and the answer is 29.
- **Taking the smallest digits first.** Small digits cover little, so more of them are needed. Let them run `example-1`: that way gives 1234, and the answer is 19.
- **Forgetting what is left.** Above 45 the digits run out. Let them run `forty-six`: without a check on what is left, all nine digits come back as an answer.
- **Returning 0 for a total of 0.** No digit was taken, and 0 is not a positive integer. Let them run `zero-sum`.
- **Using a digit twice.** Taking 9 as often as it fits gives 99 for a total of 18. Let them run `eighteen`: the answer is 189.

## Prerequisites

- What each place in a number is worth: ones, tens, hundreds.
- A loop that counts down.
