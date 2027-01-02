## Pattern

Make a problem smaller without changing its answer. First cut the huge number down to a small leftover, then keep shrinking the small pair.

## Key insight

Cut b into pieces as long as a. Any divisor of a divides every whole piece, so only the part left over can matter. So a and that leftover have the same greatest common divisor as a and b.

## Questions that lead there

1. Show `question`. What is the answer for each column, and how did you find it?
2. Now b has 250 digits. Why can't we put it in a normal integer?
3. You have read 4, and the next digit is 5. What number have you read so far? If 12s don't matter, what do you need to keep?
4. Show `read-digits`, then step through it. Why is it safe to forget the 12s we took out?
5. How large can the answer be, at most? Which numbers are worth testing?
6. Show `every-divisor`, then step through it. Why do 11 down to 7 need no read of b?
7. How many numbers would we count through when a is a billion and b is 1?
8. Show `same-divisors` up to the pieces. What does 6 leave over from each 12? Which piece decides whether 6 divides b?
9. Show the rest of it. So which small pair has the same answer as 12 and 45764?
10. Can the same step shrink 12 and 8? Show `shrink`, then step through it.
11. When do we stop, and which of the two numbers is the answer?

## Traps

- **Returning the leftover of b.** Ask whether that leftover must divide a. Let them run `remainder-trap`: it returns 4, not 2.
- **Turning b into a normal number.** A floating-point number keeps only about 16 digits of it. Let them run `several-queries`, where the last b has 30 digits.
- **Adding the digits without the × 10.** Ask what 4 then 5 reads as. Let them run `twelve-and-five-digits`: the digits add up to 26, so it returns 2, not 4.
- **A 32-bit leftover.** Ask how large `leftover × 10 + digit` can get when a is a billion. In C++ and Java it needs 64 bits.

## Prerequisites

- The remainder of a whole-number division.
- Reading a string one character at a time.
- What a common divisor is.
