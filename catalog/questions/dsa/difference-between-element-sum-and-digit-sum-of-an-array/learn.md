## Pattern

Single-pass simulation with digit decomposition via base-10 arithmetic.

## Key insight

For any positive integer, repeatedly applying modulo 10 and integer division by 10 extracts every decimal digit from right to left in logarithmic time proportional to the number of digits. Because each value is at least its digit sum, element sum always meets or exceeds digit sum.

## Questions that lead there

1. Can you accumulate both the element total and the digit total in the same pass?
2. How do you extract digits from an integer without string conversion?
3. When is the element sum exactly equal to the digit sum?
4. What happens when a number contains repeated digits or trailing zeros?

## Traps

- **De-duplicating digits.** Counting only unique digits within a number instead of all digits fails `double-count-trap`.
- **Omitting single-digit numbers from digit sum.** Skipping numbers below 10 in the digit sum because they equal their digits fails `single-one-digit`.
- **Handling numbers with trailing zeros.** Forgetting that 0 is a valid digit that adds 0 to the sum while updating the value fails `ends-in-zeros`.

## Prerequisites

- Modulo arithmetic and integer division.
- Single-pass array traversal.
