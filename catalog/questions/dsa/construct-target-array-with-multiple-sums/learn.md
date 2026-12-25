## Pattern

Work backwards from the target with a max-heap: undo the last move on the largest entry, and let one division stand for many undos in a row.

## Key insight

A move leaves an entry larger than all the others put together. Only one entry can be that large, so the last move is forced. Undoing it takes away the sum of the others. Undoing the same entry again takes away the same sum, so the remainder after one division is where those undos end.

## Questions that lead there

1. Show `question`. Which entry would you change first to reach 3, 5, 9? Can you be sure?
2. Look at the target instead. Which entry was set last, and how can you tell? Show `last-move`, one stage at a time.
3. Why can't two entries both be larger than the sum of the others?
4. What did the last entry hold just before its move?
5. When do you stop and say true, and when do you say false? Show `one-at-a-time`, then step through it.
6. Now the target is a billion, 1 and 1. How many rounds is that?
7. Which entry do those rounds change, and what does each one take away? Show `many-at-once`, one stage at a time.
8. What does a remainder of 0 tell you? Show `nothing-left`.
9. Is that still true when the others add up to 1? Show `beside-a-one`.
10. Is one look at the largest entry enough? Show `one-look-is-not-enough`, then step through it.
11. How much of the total goes away in each round?

## Traps

- **Undoing one move per round.** Ask: "How many rounds does a billion beside two ones need?" Let them run `huge-pair-small-rest`.
- **Checking the largest entry only once.** Ask: "What does the array look like after that undo? Can a move leave it?" Let them run `one-step-trap`.
- **Saying no to every remainder of 0.** Ask: "Can you build 5 and 1 by hand?" Let them run `pair-with-one`.
- **Forgetting the single entry.** Ask: "What is the sum of the others when there are none?" Let them run `example-3`.
- **A total in 32 bits.** Ask: "What do 50,000 entries of a billion add up to?" Let them run `all-at-limit`. A 32-bit total beside 64-bit values never finishes there. With every value in 32 bits it passes by luck, so ask even when it passes.

## Prerequisites

- A max-heap, and the cost of taking one entry out and putting one in.
- Division with a remainder.
- Sums that can grow past 32 bits.
