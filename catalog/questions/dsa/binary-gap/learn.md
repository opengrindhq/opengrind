## Pattern

One pass over the bits, remembering the last 1 bit you met.

## Key insight

Only neighbouring 1 bits form a gap, so one remembered position is enough. Each new 1 bit is measured against the one before it, and the widest of those measurements is the answer.

## Questions that lead there

1. Which digits of the binary form matter, and which ones can you ignore?
2. Take 35. Which two 1 bits are neighbours? Which pair is the wider?
3. When you reach a 1 bit, what do you need to remember about the 1 bits before it?
4. Does the answer depend on the zeros between two 1 bits, or only on their positions?
5. What do you keep as you go, and what do you return at the end?

## Traps

- **Taking the first gap.** Ask whether the first gap is always the widest. Let them run `trap-low-pair`.
- **Keeping the smallest gap.** Ask which gap the question wants. Let them run `trap-low-pair`.
- **No neighbours at all.** A single 1 bit has no gap, so the answer is 0. Let them run `two` and `sixty-four`.

## Prerequisites

- Binary form of a whole number, and what each bit position is worth.
- Reading bits with a shift and a mask.
