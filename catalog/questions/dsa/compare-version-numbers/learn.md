## Pattern

Two pointers, one in each string, moving forward together. Each step reads one whole unit from both and decides at the first unit that differs.

## Key insight

A revision is a number, not text, and a missing one is zero. So read one number from each string, compare the two, and forget them if they are equal. A string that has run out gives zero without any extra code.

## Questions that lead there

1. Show `question`. Which revision decides this example, and what are its two values?
2. Which is larger, `4.9.1` or `4.10`? What does comparing the text say? Show `as-text`, then step through it.
3. What should `02` become before you compare it with `2`?
4. In `10.02` and `10.2.0.3`, what do you compare the third revision with? Show `padded-lists`, then step through it.
5. Once a pair is equal, do you ever look at it again? So do you need the lists?
6. You have read a 1 and the next character is a 0. What is the number now? Show `read-digits`, then step through it.
7. How do you know that a number is complete?
8. Where should each position be after one revision is read?
9. One string has run out. What number does your reading code give for it? Show `in-step`, then step through it.
10. When may the loop stop?

## Traps

- **Comparing revisions as text.** Ask whether 10 comes before 9 as text, and whether it is smaller as a number. Let them run `trap-nine-ten`.
- **Comparing lists without padding.** Ask whether 1.0.0 and 1 are the same version. Let them run `trap-trailing-zero`.
- **Stopping at the shorter version.** Ask what the rest of the longer version could still hold. Let them run `shorter-smaller`.
- **Staying on the dot.** Ask which character the next read starts on. Let them run `example-1`.

## Prerequisites

- Reading a string one character at a time.
- Building a number from its digits: multiply by 10, then add the next digit.
