## Pattern

Try every subset with a bitmask, and test each one with bit operations.

## Key insight

Guess who is good, and every claim becomes true or false. Only the good people's claims must be true, because a bad person may say anything.

## Questions that lead there

1. Show `question`. Person 0 says person 1 is good. Can you trust that yet?
2. Show `one-guess` up to the guess. If only person 1 is good, whose claims have to be true?
3. Show the rest of `one-guess`. Person 2's claim is false here. Why is the guess still fine?
4. Each person is good or bad. How many guesses are there for 3 people, and for 15?
5. How could counting from 0 upwards list every guess once?
6. Show `every-guess`, then step through it. Before each step, ask which claims are tested and whether they are true.
7. We already have a group of 2 that passes. Is another group of 2 worth testing?
8. In how many ways can one good person's claims clash with the group?
9. Show `claim-digits`, then step through it. What does a 1 in the third row mean, and in the fifth?
10. What is the cost for `n` people?

## Traps

- **Checking only the "good" claims.** Ask: "Person 0 is good and calls person 1 bad. Can person 1 be in the group?" Let them run `trap-bad-claim`, where this returns 3 and the answer is 2.
- **Making bad people's claims true as well.** Ask what a bad person is allowed to say. Let them run `all-call-bad`, where this returns 0 and the answer is 1.
- **Assuming bad people always lie.** A bad person may tell the truth. Let them run `example-1`, where this returns 0 and the answer is 2.
- **Reading a 2 as "bad".** This comes from a bare else branch. Let them run `nobody-speaks`, where this returns 1 and the answer is 3.
- **Starting the best at 1.** Ask whether someone must be good. Let them run `cycle-of-claims`, where the answer is 0.

## Prerequisites

- Binary numbers, and the operations and, or, not and shift.
- Listing the subsets of a small set.
