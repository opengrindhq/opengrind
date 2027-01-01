## Pattern

A greedy check on neighbours. One good pair settles the whole list, so a single pass over the pairs is enough.

## Key insight

With three or more values, some cut always leaves a piece of exactly two neighbours, so some pair must reach `m`. One such pair is also enough. Cut the other values off the ends one at a time, and every piece left still holds the pair.

## Questions that lead there

1. Show `question`. Which pieces are fine whatever `m` is?
2. Does the whole list have to reach `m`? Why not?
3. How would you decide with no cleverness at all? Show `every-piece`, then step through it.
4. Stop at the piece `4, 3, 2`. It reaches 8. Why is it crossed out?
5. Look at the finished grid. What do all the longer green pieces have in common?
6. Say one pair reaches `m`. Which values would you cut off first, and why is each cut allowed? Show `keep-the-pair`.
7. So what is the least you need to look at? Show `pair-found`, then step through it.
8. What if no pair reaches `m`? Try to cut three values without leaving a pair. Show `no-pair`.
9. What about a list of one or two values?

## Traps

- **Adding up the whole list.** Ask what the smaller pieces add up to. Let them run `all-ones-four`.
- **Checking only that a first cut exists.** Ask what happens to the part that is left. Let them run `example-2`.
- **Checking only the pairs at the two ends of the list.** Let them run `middle-pair`.
- **Adding the first and last values.** They are never side by side in a longer list. Let them run `ends-are-heavy`.
- **Asking for more than m.** Reaching the target exactly is enough. Let them run `all-twos-four`.
- **Forgetting the list of two values.** Ask what its only cut leaves. Let them run `two-values`.

## Prerequisites

- Arrays and a single pass over them.
- For the first approach, filling a grid of answers from shorter pieces to longer ones.
