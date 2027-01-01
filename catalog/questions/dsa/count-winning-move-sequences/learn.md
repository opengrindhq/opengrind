## Pattern

Dynamic programming over rounds: a count for each last move and each lead, carried from round to round.

## Key insight

What can still happen depends only on Bob's last move and his lead. So count the plays that agree on both, and move them on together.

## Questions that lead there

1. Show `question`. Who takes each round, and what may Bob not do?
2. Do we need both players' points, or is one number enough to say who wins?
3. How would you count Bob's wins with no cleverness at all? Show `all-plays`, then step through it.
4. How many plays is that for 40 rounds?
5. Show `same-spot` up to the two plays. After round 2 the leads are equal. Can we treat the plays as one yet?
6. After round 3, what is the same about them? Now show the next round. Can they ever end differently if Bob finishes them the same way?
7. So what do we have to remember after each round, and what can we forget?
8. Bob has just played F. Which lines hold the plays that could come before it?
9. He wins the round. What happens to the lead of every one of those plays? Show `lead-rows`, then step through it.
10. Which boxes make the answer?

## Traps

- **Letting Bob repeat.** Ask: "Bob wins round 1 with E. May he play it again?" Let them run `pair-ww`.
- **Counting a level score as a win.** Ask what "strictly more" means with one round. Let them run `single-f`.
- **Overwriting a line that is still needed.** Filling the new counts on top of the old ones mixes two rounds. Let them run `example-2`.
- **Leaving out the modulus.** Ask how the number of plays grows with each round. Let them run `all-w-forty`.

## Prerequisites

- Arrays of arrays, and shifting an index so it is never negative.
- Adding numbers modulo a limit.
