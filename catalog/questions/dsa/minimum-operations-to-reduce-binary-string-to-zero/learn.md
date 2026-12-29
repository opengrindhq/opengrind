## Pattern

Work out what each binary digit costs, then add up the costs, instead of running the whole process.

## Key insight

Every step touches only the last digit. A subtraction turns a 1 into a 0, and a halving drops a 0. So each 1 costs one subtraction, and each digit after the first 1 costs one halving.

## Questions that lead there

1. Show `question`. Is there ever a choice about which step to take?
2. How can you tell from the last digit whether the number is odd?
3. The string can have 500 digits. What goes wrong if you store the number in a 64-bit integer?
4. Show `every-number`, then step through it. What does subtracting 1 do to the digits? What does halving do?
5. Look down one column. Does a digit ever change before it becomes the last one?
6. So what does a 1 cost in all? What does a 0 cost?
7. Which digit is never halved away, and why?
8. What do the zeros in front of the first 1 cost?
9. Can you count the steps without making any of the numbers? Show `cost-by-digit`, then step through it.
10. What should you return when the string has no 1 at all?

## Traps

- **Counting leading zeros as digits.** Ask: "Does a zero in front ever get halved away?" Let them run `leading-zeros-trap`.
- **No check for a string of zeros.** Ask what the number of digits minus one gives when no digits are left. Let them run `zeros-only`.
- **Charging the first 1 a halving.** Ask what the number is right after its last subtraction. Let them run `one-bit`.
- **Counting only the digits.** Ask what an odd number costs before it can be halved. Let them run `two-ones`.
- **Storing the number in 64 bits.** Ask how many digits fit. Let them run `all-ones-500`.

## Prerequisites

- Reading a small binary number.
- Odd and even numbers, and halving.
- A single pass over a string.
