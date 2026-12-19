## Pattern

Dynamic programming over the numbers 0 to n: each answer is built from the answer of a smaller number, already stored in the list.

## Key insight

Shifting a number right one place drops only its last bit and leaves a smaller number. So its count of ones is that smaller number's count, plus the bit that fell off: `ans[i] = ans[i >> 1] + (i & 1)`.

## Questions that lead there

1. Show `question`. How would you count the ones in one row by hand?
2. How can code read a number's last bit, and then get rid of it? Show `count-each`, then step through it.
3. How much work is that for n of 100,000? Is anything read more than once?
4. Look at rows 3 and 6 together. What do their binary forms share?
5. What does shifting 6 right one place give? Which bit is lost, and which are kept?
6. So how many ones does 6 have, if you already know the count for 3?
7. When you reach `i`, is the count for `i >> 1` already in the list? Why? Show `drop-last-bit`, then step through it.
8. Where does the filling start, and what goes in box 0?

## Traps

- **Adding one only on odd numbers.** Ask: "How many ones does 4 have, next to 3?" Put up the odd-shortcut picture, and let them run `four`.
- **Adding the wrong last bit.** Ask whose bit fell off in the shift: the number's own, or the smaller number's?
- **Leaving out zero.** The list starts at box 0, and n can be 0. Let them run `zero-only`.
- **A list one box short.** The list has n + 1 boxes, so the loop must reach n itself.

## Prerequisites

- Binary numbers, and reading the last bit with `& 1`.
- Shifting right by one place.
- Filling a list in order, reusing earlier entries.
