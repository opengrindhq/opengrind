## Pattern

A sliding window over the part you leave: takes from the two ends turned into one block in the middle.

## Key insight

You own k of a letter exactly when at most its total minus k stay in the middle block. Fewest takes means the longest block within all three limits. Adding a letter never lowers a count, so a window finds it in one pass.

## Questions that lead there

1. Show `question`. Would you take an end whose letter you don't need?
2. Show `needed-ends`, then step through it. Where is the letter that is missing when it stops?
3. Does the order of the takes change what you own? So which two numbers describe any set of takes?
4. How would you try them all? Show `every-cut`, then step through it.
5. How many pairs is that for 100,000 letters?
6. Whatever you take from the ends, what shape is the part that is left?
7. The string holds three c's and you must own one. How many c's may stay?
8. All three letters have a limit like that. Which block within the limits do you want, and why?
9. A block is over a limit. Can a later end ever fix it? So what do you do with its first letter?
10. Show `window`, then step through it. When the second b arrives, why isn't one drop enough?
11. There is a loop inside a loop. How many times can one letter come in, and how many times can it leave?

## Traps

- **Taking an end only when its letter is needed.** Show the needed-ends picture and ask what sits behind the two ends. Let them run `greedy-trap`.
- **Using only one end.** Ask what the shortest take from the left alone costs, then from the right alone. Let them run `one-side-trap`.
- **Dropping only one letter.** Ask whether the letter that left was the one over its limit. Let them run `example-4`.
- **Skipping the check on the totals.** Ask what the limit is for a letter the string doesn't have. Let them run `aab-no-c`.
- **Not allowing zero takes.** Ask what you need when k is zero. Let them run `k-zero-six`.

## Prerequisites

- Counting the letters of a string.
- Prefix counts: how many of each letter the first positions hold.
- Moving two positions forward over a string.
