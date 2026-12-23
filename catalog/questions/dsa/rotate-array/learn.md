## Pattern

Rearranging a list in place by reversing whole blocks of it, so that every write is half of a swap and nothing is lost.

## Key insight

Once full turns are taken off k, a rotation only changes which of two blocks comes first. Reversing the whole list puts both blocks in the right places, but each one reads backwards. Reversing each block on its own puts its order right.

## Questions that lead there

1. Show `question`. Where does the 50 go, and what happens to every other value?
2. What is the simplest single move that you could repeat? Show `one-move`, then step through it.
3. Stop after move 6. What do you notice about the list? So how many of the 8 moves matter?
4. How much work is this for 100,000 values and a k near 100,000?
5. Where does the value at index `i` end up? Write it as one formula. Show `new-places`, then step through it.
6. What does the new list cost? What goes wrong without it? Show `lost-values`, then step through it.
7. Which operation on two places never loses a value?
8. Show `two-blocks` at its start. Which values must come to the front, and what must stay true inside each block?
9. If you reverse the whole list, where is each block, and what is wrong with it? Step once to check.
10. How do you repair one block without touching the other? Step to the end.
11. How do you reverse a stretch with swaps alone? Show `swaps`, then step through it.
12. What do the three reversals do when k is a multiple of the length?

## Traps

- **Leaving k as it is.** Ask what a k of 7 does to three values, and what "the first 7 values" would mean. Let them run `far-beyond-length`, then `double-wrap`.
- **Writing into the list while still reading it.** Ask whether the value already at that place has been moved. Let them run `ordinary-shift`.
- **Missing the last value of a stretch.** Both ends belong to the stretch, so the first block is positions 0 to k - 1. Let them run `two-values`.
- **Tripping on a k of zero.** The first block is empty, and its reversal must do nothing. Let them run `no-move`, then `full-turn`.

## Prerequisites

- Arrays and index arithmetic, including the remainder, `mod`.
- Two indices moving toward each other, to swap the ends of a range.
