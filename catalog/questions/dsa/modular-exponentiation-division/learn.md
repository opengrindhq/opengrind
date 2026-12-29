## Pattern

A division under a modulus becomes a multiplication by the modular inverse, found with the extended Euclidean algorithm. The power itself comes from repeated squaring.

## Key insight

After whole Ms are dropped, dividing by C no longer works, but multiplying does. If C times some number leaves 1 over, multiplying by that number undoes C. We can find it quickly by measuring M with C, then each leftover with the next, while counting how many Cs make each length.

## Questions that lead there

1. Show `question`. What would you do first, and how many digits could the full power have?
2. You keep only what is left over after whole Ms. Is that safe while you multiply? Why?
3. The power 512 has become 6. Now divide by 8. What goes wrong?
4. Which number could you multiply 8 by, so that it counts as 1 when whole 11s are dropped? Show `try-each`, then step through it.
5. Why does multiplying by 7 undo the 8 in 512?
6. How long could that search take when M is a billion? And the nine multiplications when B is a billion?
7. The copies of A are all equal. If you work out one pair, which other pairs do you know? Show `brick-rows` and step through it. What happens to a brick with no partner?
8. Back to the search. Whole 11s are free, so length 11 takes no 8s, and length 8 takes one. What length is left over when you cut 11 by 8, and how many 8s make it?
9. Show `measure-down`. Predict each new length and its count before you step.
10. Pick one column of the table and check it. Does its count times 8 really leave that length?
11. Why must the last length be 1 here? Which promise in the question gives you that?
12. The last count is −4. How do you turn it into a number you can use?

## Traps

- **Dividing the remainder by C.** The remainder is often not a multiple of C. Ask what 144 leaves modulo 35, and whether 6 divides that. Let them run `composite-modulus`.
- **Using C to the power M minus 2.** That needs a prime M. Ask what 2 times their number leaves when M is 9. Let them run `fermat-trap`.
- **Leaving the count negative.** In C++, Java and JavaScript the remainder of a negative number is negative. Let them run `square-cancels`.
- **Multiplying remainders in 32 bits, or as JavaScript numbers.** Two of them can reach almost a billion billion. Let them run `big-free-base`.
- **Multiplying one copy at a time.** The result is right, but far too slow. Let them run `max-exponent`.

## Prerequisites

- What a remainder is, and the mod operator.
- The greatest common divisor, and what it means for it to be 1.
- How large a 32-bit and a 64-bit integer can get.
