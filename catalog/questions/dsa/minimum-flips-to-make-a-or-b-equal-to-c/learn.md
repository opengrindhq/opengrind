## Pattern

Break the number into its binary digits, and handle one position at a time. Each position is independent.

## Key insight

Each digit of the OR depends only on the digits at the same position of `a`, `b` and `c`. Where `c` has a `0`, every `1` in `a` and `b` must go. Where `c` has a `1`, one flip is needed only when neither number has a `1` there. Adding the cost of each position gives the answer.

## Questions that lead there

1. Pick one binary digit position. What must `a` and `b` hold there so that the OR matches `c`?
2. Where `c` has a `0`, which digits must change, and how many?
3. Where `c` has a `1`, when is one flip enough? When would no flip be needed?
4. Can a flip at one position change the answer at another?
5. How many positions does the loop need for numbers up to 10⁹?

## Traps

- **Only setting bits.** Ask: "What happens to a bit that both numbers have, when c does not?" Let them run `missing-bit`.
- **Counting a difference as one flip.** Ask: "If both numbers have a one where c has a zero, how many digits have to change?" Let them run `both-ones-cleared`.

## Prerequisites

- Binary digits and their positions.
- Bitwise OR, and reading one digit with a shift and a mask.
