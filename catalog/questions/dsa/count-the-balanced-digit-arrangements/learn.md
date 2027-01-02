## Pattern

Dynamic programming over digit values, with a box for how many digits the even side has and their sum.

## Key insight

Only which digits each side gets decides the balance. Ways that give the even side the same number of digits and the same sum finish the same way, so they can share one count.

## Questions that lead there

1. Show `question`. Which places are tinted, and what must be equal?
2. How would you count with no cleverness? Show `every-arrangement`, then step through it.
3. How many arrangements could 80 digits have?
4. If you reorder only the digits at even indices, does the balance change?
5. So what do we really have to decide? What must the even side add up to, and what if the total is odd?
6. Show `share` and stop at the first green row. How many orders does a side with two equal digits have?
7. Why do we multiply the two sides' orders? Step to the end and add up the green rows.
8. Two ways have put in the same number of digits with the same sum. Can the later digits tell them apart?
9. Show `boxes` and step through it. Which two boxes feed the corner box, and why?
10. A box doesn't know which copies it holds. When can we divide for the repeats?

## Traps

- **Treating equal digits as different.** Ask: "If the two 1s swap places, does the string change?" Let them run `repeats-trap`: the count comes out as 16, not 4.
- **Checking the sum but not the size.** Ask whether one 3 alone could fill the even side. Counting it on `example-1` gives 12, not 8.
- **Forgetting the odd total.** Rounding half the total down finds arrangements that aren't balanced. Let them run `odd-total`, where the answer is 0.
- **Dividing a remainder.** After a modulus, plain division gives a wrong count. Let them run `zeros-then-nines`, then bring in the inverse.

## Prerequisites

- Factorials, and counting the orders of a list with repeated items.
- Filling a grid of answers from earlier answers.
- Remainders, and multiplying by an inverse in place of dividing.
