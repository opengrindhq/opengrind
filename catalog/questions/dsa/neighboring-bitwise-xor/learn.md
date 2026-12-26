## Pattern

A ring where each entry links two neighbours. Fix one value, walk round once, and check that the walk comes back to where it began.

## Key insight

One bit and the entry beside it give the next bit. So the first bit decides all the others. Suppose it is 0 and walk round the ring: the closing entry must lead back to 0. Starting from 1 flips every bit and changes no entry, so one walk is enough.

## Questions that lead there

1. Show `question`. What does a 1 on a line tell you about its two bits? What does a 0 tell you?
2. How could you answer with no clever idea at all? Show `every-original`, then step through it.
3. How many originals are there for 4 bits? For 5? For 100,000?
4. Suppose you know one bit is 0 and the entry beside it is 1. What is the next bit? Did you have a choice?
5. So how many bits do you really have to guess? Show `ring-closes`, then step through it as far as the last bit.
6. One entry is left. Which two bits does it link, and what must the walk give there? Now show the last step.
7. What changes if the first bit is 1 instead of 0? Do you need a second walk?
8. Show `ring-fails`, then step through it. At which step do you first know the answer?
9. What do you need to remember during the walk?

## Traps

- **Leaving out the closing entry.** The bits can always be filled in, so code that stops there returns true every time. Ask which entry has not been used. Let them run `odd-ones-trap`.
- **Counting the zeros.** Ask what a 0 does to the next bit, and what a 1 does. Let them run `odd-zeros-trap`.
- **Saying true for any single bit.** Ask which two bits the entry compares. The only entry is the closing one, and it compares the bit with itself. Let them run `single-one`.

## Prerequisites

- XOR of two bits: 1 when they differ, 0 when they match.
- A ring in an array: after the last index comes index 0.
