## Pattern

A number built one digit at a time, where only its remainder is carried to the next step.

## Key insight

The next repunit is ten copies of this one, plus 1. Whole multiples of k in those copies never leave anything over, so the remainder alone decides the next remainder. There are only k possible remainders, so k lengths without a 0 mean that there is no answer.

## Questions that lead there

1. Show `question`. How many repunits are there of each length? So in what order would you try them?
2. How do you get the next repunit from the last one? Show `grow`, then step through it.
3. Which digits does each step divide again? What does that cost when k is 100,000?
4. How is 111 made out of 11s? Show `ten-copies` up to the ten copies.
5. What does each 11 leave over after dividing by 7? What can the whole 7s add to the final remainder? Now show the sevens crossed out.
6. So what is the least you need to keep from one length to the next? Show `carry`, then step through it.
7. How many different remainders can there be? What happens after one comes back?
8. When is it safe to give up? Show `circle`, then step through it.
9. Can the answer be as long as k itself? Show `stop-early`, then step through it.

## Traps

- **Looping one length short.** Ask: "Can the answer be as long as k itself?" Let them run `nine-length-equals-k`.
- **Keeping the whole repunit in a 64-bit integer.** Ask what happens to it after 20 digits. Let them run `long-answer-wraps`.
- **Looping until the remainder is 0, with no limit.** Ask what stops the loop when no repunit works. Let them run `no-answer-for-four`.

## Prerequisites

- Division with a remainder, and the % operator.
- A loop that stops after a known number of steps.
