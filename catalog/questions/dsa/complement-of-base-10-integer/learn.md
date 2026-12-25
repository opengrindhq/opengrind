## Pattern

Choosing which bits to change: build a second number whose ones mark those bits, then combine the two in one operation.

## Key insight

XOR with 1 flips a bit, and XOR with 0 keeps it. So a run of ones exactly as long as n flips every bit of n and leaves the leading zeros alone. That run is one less than the smallest power of two above n.

## Questions that lead there

1. Show `question`. What goes in each empty box, and what number do they make?
2. Why do the zeros in front of the highest 1 not count?
3. How would you do this with the binary text? Show `text-flip`, then step through it.
4. What does that version store that you could do without?
5. Take one bit and one other bit. Which operation gives the opposite of the first bit when the other is a 1?
6. What does the same operation give when the other bit is a 0?
7. So which number would you put under 12 to flip its four bits and nothing else?
8. What is one less than 16, written in binary? Show `all-at-once`, then step through it.
9. In the last step, why does the grey column stay 0?
10. Now try n = 0. Where does the power of two stand this time? Then show `zero-lost`.

## Traps

- **Forgetting zero.** Ask how 0 is written in binary, and what its complement is. Let them run `zero-input`.
- **A run of ones that is one too short.** Ask what happens when n is itself a power of two and the doubling stops at n instead of above it. Let them run `four-high-bit`.
- **Flipping every stored bit with NOT.** Ask what happens to the zeros in front of the highest 1. Let them run `example-1`.

## Prerequisites

- Binary numbers, and what each bit is worth.
- Powers of two, and how they look in binary.
