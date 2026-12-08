## Pattern

Work on the bits of the number. Each bit has one job: flip it.

## Key insight

Flipping a bit is the same as combining it with a 1 in a particular way. A run of ones, as long as the number's binary form, flips every bit the number has and changes nothing else. The number's own bits are the only ones that need flipping, so the run must be exactly that long.

## Questions that lead there

1. What are the bits of 12, and what are the bits of its complement?
2. How many bits does the complement need? Is it the same count as the number's bits?
3. Which single bit operation gives 0 for 1 and 1 for 0, when the other input is a 1?
4. How would you make a run of ones as long as the number's binary form?
5. What run of ones do you get for the number 0, if you count its bits as none? What should its complement be?

## Traps

- **Forgetting zero.** Ask: "What is the binary form of 0, and what does its complement look like?" Let them run `zero-input`.

## Prerequisites

- Binary form of whole numbers and how bits are written.
- Bit operations on integers, at least one of them.
