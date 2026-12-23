## Pattern

Binary search on the answer: test a guess, and rule out every guess on one side of it.

## Key insight

For a fixed `n`, a bigger guess always gives a bigger power. So one test in the middle settles a whole side: too small rules out everything below, too big rules out everything above.

## Questions that lead there

1. Show `question`. Which number goes in all three boxes? How would you check it?
2. With no cleverness at all, how would you find it? Show `scan-each`, then step through it.
3. When the scan reaches 4 and gets 16, why can it stop?
4. How many guesses could the scan need when `n` is 1 and `m` is a billion?
5. What do the powers look like as the guess grows? Show `one-split`, one stage at a time.
6. You test one guess and its power is too small. Which other guesses are settled? What if it is too big?
7. What is the smallest root there could be, and the largest? When is the root `m` itself?
8. Which guess should you test first? Show `halve-guesses`, then step through it.
9. While testing 14, do you need all three multiplications? Show `stop-early`, then step through it.
10. What happens to `low` and `high` when there is no root? Show `no-root`, then step through it.

## Traps

- **Taking the root with decimals.** Ask: "What does 1000 to the power one third come out as? What is left when you cut off the decimals?" Let them run `cube-of-a-thousand`.
- **Starting high at half of m.** Ask: "Can the root be bigger than half of m? What if n is 1?" Let them run `first-power-of-three`.
- **Multiplying on past m.** Ask how big half a billion gets after 30 multiplications. A 64-bit integer can't hold it.
- **Returning the closest guess.** The power must equal m. Let them run `one-billion-square`, which has no whole root.

## Prerequisites

- What it means to raise a number to a power.
- Binary search on a sorted list.
