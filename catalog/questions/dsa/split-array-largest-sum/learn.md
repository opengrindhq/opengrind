## Pattern

Guess the answer, then check the guess with one greedy pass. Keep the guesses that work and throw away the rest.

## Key insight

If the largest part may be at most X, you can check that with one pass: fill each part until the next number would push it over X, then start a new part. If that needs k parts or fewer, X works. Any larger X also works, so the working values form a range that starts at some smallest X. Finding that smallest X takes only about 30 checks for these limits.

## Questions that lead there

1. How many ways are there to cut 1000 numbers into 50 parts?
2. What is the smallest the answer could possibly be? What is the largest?
3. If X works, does X plus one work too?
4. For a fixed X, how many parts do you need, and how do you count them in one pass?
5. Once you can test one X quickly, how many values of X do you have to test?

## Traps

- **Starting the cap at the average.** Ask what happens when one number is larger than the average share. Let them run `average-trap`.
- **Closing each part at the average share.** Ask how heavy the last part can become when the earlier ones stop early. Let them run `average-greedy-trap`.
- **Ignoring one big number.** Ask what the largest part must be at least. Let them run `big-spike`.

## Prerequisites

- Prefix sums and a single pass over an array.
- Searching a range of whole numbers by halving it.
