## Divide by 7 and collect the remainders

Base 7 works like base 10, with 7 in place of 10. The last digit is the remainder when you divide by 7. Dividing by 7 again removes that digit, and the quotient holds the other digits. Repeat until the quotient is 0.

The digits come out last first, so reverse them at the end. The sign does not affect the digits. Work on the size of the number, and add a minus sign in front if the input was negative. Zero is the one case with no digits, so return `"0"` for it.

Walk through the first example, `num = 49`:

| Divide | Quotient | Remainder (digit) |
|---|---|---|
| 49 by 7 | 7 | 0 |
| 7 by 7 | 1 | 0 |
| 1 by 7 | 0 | 1 |

The digits, last first, are 0, 0, 1. Reversed, they give `100`.

Each division by 7 shrinks the number, so the loop runs about log base 7 of the size, which is at most 9 times for values up to 10^7. The digits take the same space.
