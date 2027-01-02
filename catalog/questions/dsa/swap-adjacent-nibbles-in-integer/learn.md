## Pattern

Moving groups of bits with masks: keep one group, shift it, and join it with the other.

## Key insight

Every left digit moves one place right, and every right digit moves one place left. So two shifts do all four swaps, as long as each group is alone when it moves.

## Questions that lead there

1. Show `question`. Which digit does each one trade places with? What would the first pair become?
2. How would you do this with text? What must you take care of when `n` is small?
3. How many bits is one hex digit? So how far does a digit move, in bits?
4. Show `one-pair` at its start. Which bits must be gone before the left digit can move?
5. What does AND do with a 1? And with a 0? Now step through `one-pair`.
6. In the last step of `one-pair`, why can OR join the two rows without mixing any bits?
7. Look at all four pairs. How many different moves do you see?
8. Which number keeps every left digit and clears every right one? Show `all-pairs`, then step through it.
9. What if you clear before the right shift only? Show `leak`, then step through it. Where does the 2 land?

## Traps

- **Clearing before only one shift.** Ask where each left digit lands when the whole number moves left. Let them run `low-byte-trap`, where 33 must become 18.
- **Shifting the groups the wrong way.** Ask which way the left digit of a pair has to go. Let them run `sixteen`, where the answer is 1.
- **Dropping the leading zeros.** Text made without padding has one digit for 1, so there is nothing to swap it with. Let them run `one`.
- **Masks that are too short.** `0xF0F0` keeps nothing in the first four digits. Let them run `top-bit-only`.
- **Swapping bytes, not digits.** That changes the order of the pairs and leaves each pair as it was. Let them run `example-1`.
- **A negative answer in JavaScript.** Without `>>> 0` at the end, an answer with its top bit set comes out negative. Let them run `example-1`.

## Prerequisites

- Hexadecimal digits, and that each one is four bits.
- AND and OR on bits, and shifting left and right.
