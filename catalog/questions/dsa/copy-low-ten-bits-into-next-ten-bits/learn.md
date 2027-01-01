## Pattern

Overwriting a group of bits with a mask: clear the places, then OR the new bits in.

## Key insight

All ten bits move the same distance, so one shift moves them together. OR can only add 1s, so the places they land on must be cleared to 0 first.

## Questions that lead there

1. Show `question`. Which bits of the answer differ from `n`, and where do their values come from?
2. How would you do it one bit at a time? How do you read bit `i`, and where does it go?
3. Show `one-at-a-time`, then step through it. In the second pass the blue bit is a 0. Why is there still work to do?
4. Could a pass ever change a bit that a later pass reads?
5. How far does each of the ten bits move? So could they all move at once?
6. Which number has a 1 in bits 0 to 9 and nowhere else? What does `n &` that number keep?
7. What does OR do when it lands on a 0? And when it lands on a 1?
8. So what must bits 10 to 19 hold before the OR? Show `clear-then-copy`, then step through it.
9. How do you build a number that clears those ten places and keeps every other bit?

## Traps

- **Skipping the clear.** Ask what a copied 0 does to an old 1. Let them run `old-bit-only`, where 1024 must become 0.
- **Losing the higher bits.** Code that returns `(low << 10) | low` drops everything above bit 19. Let them run `high-bit-kept`.
- **Shifting every bit.** `n << 10` moves the higher bits up too, not only the low ten. Let them run `mid-size`.
- **Nine ones instead of ten.** With `0x1FF`, bit 9 is never copied. Let them run `bit-nine-only`.

## Prerequisites

- Binary numbers, and numbering bits from the lowest, bit 0.
- AND, OR and NOT on bits, and shifting left and right.
