## Pattern

Binary search on the answer: pick a limit, count the amounts up to it with inclusion-exclusion, and rule out every limit on one side.

## Key insight

The count up to any limit is one division for each group of coins, added or taken away. It never drops as the limit grows. So the kth amount is the smallest limit whose count reaches k.

## Questions that lead there

1. Show `question`. Which numbers are blue, and why is 12 there only once?
2. How would you produce the blue amounts in order? Show `merge`, then step through it.
3. Why does 6 come out twice, and why must it count once?
4. How many steps is that when k is 2 billion?
5. How many multiples of 4 are there up to 12? Can you say it without listing them?
6. Bring in coin 6. Which amount is counted twice? Show `one-count` up to the second coin.
7. Which amounts do 4 and 6 both make? Is 24 the first of them?
8. Bring in coin 3 and take away what it shares with each earlier coin. Show the next stages of `one-count`. How often is 12 counted now, and how do you repair it?
9. What does a new coin do to the groups you already have? Show `build-groups`, then step through it. How many groups do 15 coins make?
10. Raise the limit by one. Can the count go down? Show `count-grows`, one stage at a time.
11. Name a limit that surely has k amounts. What do the multiples of the smallest coin tell you?
12. You count at one limit and there are enough. Which limits are settled? What if there are too few? Show `halve-limits`, then step through it.
13. Limit 14 counts exactly 6. Why isn't 14 the answer?

## Traps

- **Adding the counts with no correction.** Ask which amounts are counted more than once. Let them run `nested-multiples`.
- **Using the product of a group.** Ask for the first amount that both 20 and 25 make. Let them run `top-coins`.
- **Taking away every larger group.** Ask how often an amount made by three coins is counted after the pairs are gone. Let them run `mixed-medium`.
- **Stopping when the count equals k.** Ask whether any coin makes the limit they stopped at. Let them run `example-4`.
- **Searching only up to k.** Ask what the first amount of coin 25 is. Let them run `example-2`.
- **A 32-bit limit.** Ask how large 25 times 2 billion is. Let them run `big-coin-overflow`.

## Prerequisites

- Integer division, and what it says about multiples.
- The lowest common multiple of two numbers, from their greatest common divisor.
- Binary search on a sorted list.
