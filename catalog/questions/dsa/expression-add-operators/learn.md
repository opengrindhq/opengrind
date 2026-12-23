## Pattern

Backtracking over the choices at each gap, carrying the total so far and the last term, so no expression is ever evaluated from the start.

## Key insight

A times changes only the last term. Take that term out of the total, multiply it, and put it back.

## Questions that lead there

1. Show `question`. What can go between two neighbouring digits?
2. How would you find every answer with no cleverness at all? Show `every-expression`, then step through it.
3. How many expressions do three digits make? And ten?
4. `2+3+4`, `2+3-4` and `2+3*4` begin the same way. What is worked out more than once?
5. Say you know `2+3` is 5. How do you get `2+3+4` from that, and `2+3-4`?
6. Now get `2+3*4` from it. Which part of the 5 does the times reach?
7. So what must you remember beside the total? Show `last-term`, then step through it.
8. After `2*3`, what is the last term: 3 or 6? And after `2-3`?
9. Put it together: what does each call need to know? Show `search`, then step through it.
10. Which numbers must never be tried? Show `zeros`, then step through it.

## Traps

- **Multiplying the whole total.** Ask what 1+2*3 gives, and which part happens first. Let them run `precedence-trap`.
- **Losing the minus on the last term.** Ask what the last term of 1-2 is. Let them run `minus-then-times`.
- **Allowing a longer number that starts with zero.** Ask whether 05 may appear in an expression. Let them run `leading-zero-trap`.
- **Skipping zero altogether.** A zero on its own is a proper number. Let them run `zeros-run`.
- **Forgetting that no sign at all is an expression.** Ask what a single digit should return. Let them run `single-digit-match`.
- **Reading a long number into 32 bits.** Ask how large ten joined digits can be. Let them run `overflow-products`.

## Prerequisites

- Recursion that tries a choice, comes back, and tries the next.
- Times before plus and minus in ordinary arithmetic.
- Taking a slice of a string and reading it as a number.
