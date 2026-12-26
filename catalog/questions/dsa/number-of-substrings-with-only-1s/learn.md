## Pattern

A single scan that keeps a running count: how many 1s in a row end at the character just read.

## Key insight

Count substrings by where they end. The substrings of 1s that end at a 1 are exactly as many as the 1s in a row ending there. So each character adds the current run to the total, and a 0 sets the run back to 0.

## Questions that lead there

1. Show `question`. Which substrings of this string hold only 1s? Can you name all four?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, which 1s get read more than once? How bad is that for 100,000 1s?
4. Now pick one 1 and count only the substrings of 1s that end there. Where can they start?
5. If two substrings of 1s end at one position and the next character is also a 1, how many end at that one?
6. What happens to that count at a 0?
7. So what do you need to remember from one character to the next? Show `count-walk`, then step through it.
8. Why does no substring get counted twice?
9. How big can the total get before the modulo, when all 100,000 characters are 1s?

## Traps

- **Adding only the length of each run.** Ask how many substrings two 1s in a row hold. Let them run `runs-of-two`: it gives 6, and the answer is 9.
- **Not setting the run back to 0.** The next 1 carries on from the ones before the 0. Let them run `alternating`.
- **Adding a run only when a 0 ends it.** A run that reaches the end of the string is never added. Let them run `ones-run-seven`.
- **Forgetting the modulo, or a total that is too small a type.** The count passes 5 billion on `all-ones-max`. In C++ or Java, a 32-bit total overflows there.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running total.
- Taking a modulo, and what a 32-bit integer can hold.
