## Pattern

Remember what you have already passed, and stop at the first repeat.

## Key insight

Every value but one appears once. So the first value you meet a second time is the repeated one. A set of the values seen so far finds it in one walk.

## Questions that lead there

1. Each value except the answer appears once. What does that tell you about the first repeat you meet?
2. How many comparisons does the count-each-value check need at the largest size?
3. What is a cheap way to know whether you have passed a value before?
4. Where do the copies of the repeated value sit? Do they have to be next to each other?

## Traps

- **Looking only for neighbours.** Ask whether the copies have to be side by side. Let them run `adjacent-only-trap`.
- **Looking only a short way ahead.** Ask how far apart the two copies can be in a short array. Let them run `close-only-trap`.

## Prerequisites

- Sets, and checking whether a value is already in one.
- Reading an array once from left to right.
