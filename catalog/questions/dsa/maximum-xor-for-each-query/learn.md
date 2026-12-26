## Pattern

A running XOR: build it once, undo one number a round, and read each answer straight from its bits.

## Key insight

A 1 in `k` flips a bit of the running XOR, and a 0 leaves it. So `k` can turn every bit of the score into a 1, and the best `k` is the running XOR with all `maximumBit` bits flipped: `current ^ mask`. XORing a number in a second time removes it, so the next round is one step away.

## Questions that lead there

1. Show `question`. Which numbers are left in the third round, and which `k` are allowed when `maximumBit` is 3?
2. What is the plainest way to find the best `k`? Show `every-k`, then step through it. What is the largest score in each round?
3. How many tries is that for 100,000 rounds and a `maximumBit` of 20?
4. What does a 1 in `k` do to a bit of the running XOR? What does a 0 do?
5. Show `best-k`, then step through it. Which bit should `k` have where the running XOR has a 1, and where it has a 0?
6. Can any `k` score higher than all ones? Can two different `k` both reach it?
7. Which single number, XORed with the running XOR, flips all of its `maximumBit` bits at once?
8. How do you get the running XOR for the first round? Work it out for 1, 2 and 5 in binary.
9. The next round has lost its last number. What happens if you XOR that number in a second time? Show `undo`, then step through it.
10. What does one round cost now, and does `maximumBit` matter to it?
11. Show `mask-short`, then step through it. Where did this mask come from, and which bits of the score does it lose?

## Traps

- **Taking the mask from the largest number.** Ask: "Can the best k use a bit that no number has?" Let them run `mask-trap`.
- **Removing from the front.** Ask: "Which number does each round remove? Does your running XOR remove the same one?" Let them run `front-trap`.

## Prerequisites

- What XOR does to two numbers, bit by bit.
- Writing a small number in binary.
- Making a mask of ones with `(1 << b) - 1`.
