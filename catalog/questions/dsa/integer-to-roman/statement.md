Given a whole number `num` from 1 to 3999, return it as a Roman numeral.

Roman numerals use seven symbols. I is worth 1, V is 5, X is 10, L is 50, C is 100, D is 500 and M is 1000.

- Write the symbols from the largest value to the smallest. The number is their sum, counting a pair like IV as one value: XVI is 10 + 5 + 1 = 16.
- I, X, C and M may stand up to three times in a row. V, L and D are never repeated.
- A 4 or a 9 in any decimal place is written as a pair, with the smaller symbol first. There are only six pairs: IV (4), IX (9), XL (40), XC (90), CD (400) and CM (900).
- Each decimal place is written on its own. So 49 is XL then IX, XLIX, and never IL.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 3999`
