## Pattern

Count the choices at each position and multiply them. When the same factor repeats a huge number of times, use fast exponentiation, also called repeated squaring.

## Key insight

The digit at one position never limits another, so the count is a product: a 5 for each even position and a 4 for each odd one. Equal factors can be gathered into two powers. In a power, one multiplication gives the product of every equal pair, so each round halves the copies left.

## Questions that lead there

1. Show `question`. How many digits can position 0 hold? And position 1?
2. Does the digit at position 0 change what position 1 can hold?
3. How many good strings have two digits? And three? Show `every-string`, then step through it.
4. If `n` is 10¹⁵, how many multiplications does that loop make?
5. The loop multiplies by only two different numbers. Does the order matter? Show `two-groups` and take the first step.
6. How many positions are even, and how many are odd, when `n` is odd? Take the next step.
7. Now there are seven 5s to multiply. If you work out one pair, which other pairs do you know? Show `pair-off` and take the first two steps.
8. What happens to the copy with no partner? What do you get at any step if you multiply the result by all the copies left?
9. The 4s start with an even number of copies. What is different in their first round? Step to the end.
10. About how many rounds do 5 × 10¹⁴ copies need?
11. Two remainders can each be close to a billion. How large can their product get, and what type holds it?

## Traps

- **Swapping the two groups.** Ask: "Is index 0 even or odd, so which group gets the extra position?" Let them run `seven-positions`.
- **Halving n for both groups.** An odd length has one more even position than odd ones. Let them run `five-positions`.
- **Floating-point powers.** Ask: "How many digits does a float keep, and how many does 5 to the power 30 have?" Let them run `sixty-positions`.
- **Losing the copy with no partner.** Halving an odd count rounds down. Ask where the extra copy went, then let them run `ten-positions`.
- **One multiplication for each position.** The answer is right, but a huge length takes too long. Let them run `one-trillion`.

## Prerequisites

- Multiplying the numbers of choices when they don't affect each other.
- The remainder of a division, and taking it after each multiplication.
- A loop that updates more than one variable.
