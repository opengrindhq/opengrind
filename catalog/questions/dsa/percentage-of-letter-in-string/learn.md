## Pattern

Count the matches in one pass, then turn the count into a percentage with whole-number sums.

## Key insight

The order of the two sums decides the answer. Multiply the count by 100 first and divide by the length last. Then only the part below one percent is dropped, and that is the rounding down the question asks for.

## Questions that lead there

1. Show `question`. Which two numbers do you need, and where does each come from?
2. The answer is a whole percent, rounded down. How could you test whether 35 percent fits, without a fraction?
3. Show `whole-percents`, then step through it. Why does every percent below 35 fit, and none above 36?
4. How many whole 11s are there in 400? What does that save you?
5. Show `walk`, then step through it. At which step is something dropped, and how much is it?
6. What happens if you divide first? Show `divide-first`, then step through it. Where do the 3 matches go?
7. Would keeping the decimal fix that? Show `decimals`, then step through it. Which box first goes wrong?
8. What does your code give if the letter never appears?

## Traps

- **Dividing first.** Ask: "What is left after you divide 3 by 6 and keep only the whole part?" Let them run `banana-trap`.
- **Keeping the share as a decimal.** Ask: "Can the computer store 0.58 exactly?" Let them run `float-trap`.
- **Rounding to the nearest percent.** Ask: "2 of 3 characters match. Is the answer 66 or 67?" Let them run `two-of-three`.

## Prerequisites

- Looping over the characters of a string and keeping a count.
- Integer division, and the part it drops.
- What a percentage is.
