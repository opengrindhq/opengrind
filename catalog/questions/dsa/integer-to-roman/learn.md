## Pattern

Greedy: walk a fixed list of values from largest to smallest, and take each one while it fits.

## Key insight

Treat each of the six pairs as one more symbol with its own value. Then taking the largest value that fits never writes four I's, X's or C's in a row, because a pair takes that amount first.

## Questions that lead there

1. Show `question`. How would you write 14, and why isn't it XIIII?
2. Forget the pairs for a moment. With only the seven symbols, what would you write first for 246?
3. What do you do with the amount that is left? Show `seven-only`, then step through it. Stop at the fourth X.
4. The values still add up to 246. So what is wrong with that numeral?
5. Write the digits 1 to 9 in the ones place. Which of them need a pair? Show `nine-digits` up to where the pairs are.
6. What changes when the same digit stands in the tens place? Now show the cells for the number.
7. How much is XL worth on its own? So where could it stand in our list?
8. What has to change in the loop? Show `with-pairs`, then step through it.
9. Could this walk ever write four X's? Which entry would have taken that amount first?
10. How many entries does the list have, and how long can a numeral get?

## Traps

- **Leaving out the pairs.** Ask: "How would you write 4 with only I and V?" Let them run `forty-four`.
- **Adding pairs of their own.** Ask: "In IL, which decimal place does the I belong to, and which does the L?" Let them run `forty-nine`.
- **Putting the pairs at the end of the list.** Ask which entry 900 meets first if CM comes after D and C. Let them run `nine-hundred-ninety-nine`.
- **Using each entry only once.** Ask what 3 looks like. Let them run `three-thousand-three-hundred-thirty-three`.

## Prerequisites

- A loop inside a loop, and adding to a string.
- Decimal places: thousands, hundreds, tens and ones.
- The seven Roman symbols and their values.
