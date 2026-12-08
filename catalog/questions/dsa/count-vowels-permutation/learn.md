## Pattern

A state machine counted one step at a time: keep how many ways there are to be in each state, and move the counts forward.

## Key insight

The allowed next letters depend only on the current letter. So the number of valid strings ending in each vowel is all you need to extend them by one letter, and the five counts can be updated together.

## Questions that lead there

1. How many valid strings of length two are there? Can you list them?
2. Which letters may follow a given letter? Does the rule look at anything besides the last letter?
3. If you know how many valid strings of length `k` end in each vowel, how do you count those of length `k + 1` that end in `a`?
4. What about the other vowels?
5. How many numbers do you need to keep between steps?

## Traps

- **Forgetting the modulus.** Ask: "At what length does the exact count pass the limit, and what should the answer be then?" Let them run `length-thirty-one`.
- **Overflowing a sum.** Ask: "How big can a sum of three reduced counts get in a 32-bit integer?" Let them run `length-sixty`.

## Prerequisites

- Recurrences that depend on the previous step only.
- Reducing sums modulo a prime at each step.
