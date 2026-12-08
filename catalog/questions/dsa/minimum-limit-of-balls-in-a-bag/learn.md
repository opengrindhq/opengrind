## Pattern

Guess an answer, check whether the guess is possible, and use the result to narrow down the guesses.

## Key insight

Asking "can the penalty be at most L?" is easy to answer for one L: add up the splits each bag needs. The answer is monotone, because a bigger L never needs more splits. So the yes and no answers split the range of possible L into two halves, and a search over L finds the smallest yes in a few passes over the bags.

## Questions that lead there

1. For one bag of a balls, how many splits does it need to make every piece at most L?
2. If L works, does L + 1 work too? What does that say about the answers?
3. How many values of L could you test in order, and how long would that take?
4. Given a test for one L, how can you find the smallest L that passes with only a few tests?
5. A bag of 6 with L = 3 needs how many splits? Does your formula give that?

## Traps

- **Rounding the splits down.** Ask: "How many splits turn a bag of 6 into two bags of 3?" Let them run `six-once-trap`.

## Prerequisites

- Integer division and rounding.
- Binary search over a range of answers, with a monotone test.
