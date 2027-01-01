## Pattern

Dynamic programming over prefixes, choosing the last piece, with a separate row of answers for each shared count.

## Key insight

A last piece has one distinct count, so it adds to one row only. Growing the piece to the left one letter at a time keeps that count up to date for free.

## Questions that lead there

1. Show `question`. List every valid cut of `abab`. What number do the pieces share in each one?
2. How many ways are there to cut 2,000 letters, valid or not?
3. Say every piece must have exactly 2 distinct characters. Which last pieces of `abab` are allowed?
4. Take one allowed last piece. What do you need to know about the letters in front of it?
5. How many ways are there to cut no letters at all? Show `fixed-count`, then step through it.
6. In that run, some last pieces fit but add nothing. Why? And which valid cut did the run never count?
7. Now do that for every shared number. How often are the letters of the same piece counted?
8. Grow the last piece one letter to the left. How can its distinct count change?
9. Once you know a piece's count, which shared numbers can it help? Show `every-count`, then step through it.
10. Where is the answer when the last column is full?

## Traps

- **Using the whole string's distinct count.** Ask: "Must every piece match the count of the whole string?" Let them run `whole-count-trap`.
- **Starting the empty prefix at 0.** Ask what the very first piece adds to. Let them run `one-letter`.
- **Keeping one total for each prefix, with no row per count.** That mixes cuts whose pieces have different numbers. Ask whether `a | bc` would be counted. Let them run `example-3`.
- **Forgetting the remainder.** Let them run `repeat-a-max`.

## Prerequisites

- Filling a list of answers for longer and longer prefixes.
- Tracking which letters were seen with 26 flags.
