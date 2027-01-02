## Pattern

Simulate with a heap until the picks repeat, then count whole rounds with a division instead of running them.

## Key insight

Once the smallest number times the multiplier is above the largest, each step lands above every number that hasn't had its turn. So every `n` steps multiply each number exactly once, in the same order.

## Questions that lead there

1. Show `question`. What does one step have to find, and who wins a tie?
2. How would you find the smallest number again and again without reading the whole array?
3. Show `all-steps`, then step through it. Which positions do the steps take, and when does it become regular?
4. How long would this take with `k` at a billion?
5. What has to be true of the numbers for the picks to repeat? Compare the smallest, multiplied once, with the largest.
6. How do we get there from any array? Show `set-up`, then step through it.
7. After that, can a number be picked twice before all the others are picked once? Show `one-round`, then step through it.
8. What has changed after a whole round, and what hasn't?
9. So how many times is each number multiplied? Show `share-out`, then step through it.
10. Before you code: what if each number were reduced after every step? Show `early-remainder`, then step through it.
11. How do you multiply by the same number a hundred million times in a few steps?

## Traps

- **Taking the remainder during the steps.** Ask which number is really the smallest. Let them run `modulus-mid-run`.
- **Giving the leftover steps to the first positions.** They go to the smallest numbers after the set-up. Let them run `leftover-goes-last`.
- **Stopping the set-up when the result equals the largest.** The tie can go to the earlier number, which is then picked twice in a row. Let them run `tie-with-largest`.
- **Skipping the set-up.** Sharing out all the steps from the start is wrong when one number is far below the others. Let them run `example-1`.
- **Dividing all the steps, not the ones that are left.** The set-up used some of them. Let them run `example-4`.
- **Forgetting a multiplier of 1.** Nothing grows, so the set-up runs for every step. Ask how long that takes with a billion steps.

## Prerequisites

- A heap with pairs, and how pairs compare.
- Quotient and remainder.
- Fast exponentiation with a modulus.
