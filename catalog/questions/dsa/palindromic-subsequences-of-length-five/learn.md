## Pattern

Fix the middle of the palindrome, then count its two sides separately and multiply. The pairs before each position are saved in one read from the left. The pairs after it are counted in one read from the right.

## Key insight

Once the middle is fixed, the left pick and the right pick can't affect each other. A left pair a b only needs its mirror b a on the right, so two counts are enough. There are only 100 pairs of digits to try for each middle.

## Questions that lead there

1. Show `question`. The two picked rows spell the same five digits. Why do they count as two?
2. How would you count with no cleverness? How many ways are there to pick five positions from 10,000?
3. Write the palindrome as a b c b a. Which digit is free to be anything?
4. Show `one-middle`, one stage at a time. If the left side spells 78, what must the right side spell?
5. There are two left picks and two right picks. How many palindromes do they make, and why?
6. So what do you need to know about each side of a middle? Do you need the positions themselves?
7. A new digit arrives while you read from the left. Which new pairs does it end? Show `pairs-before`, then step through it.
8. In each step, why is the row saved before the digit is added?
9. Now read from the right. A digit joins the front of the right side. Which new pairs does it begin?
10. Show `every-middle`, then step through it. At position 3, which row makes palindromes, and why does the first row make none?
11. How much work is one middle? How much is that for the whole string?

## Traps

- **Matching a pair with itself, not its mirror.** Ask: "If the left reads 1 then 5, what does the right read?" Let them run `example-1`.
- **Adding the middle's own digit before saving its row.** Ask whether a pair before the middle may use the middle. Let them run `example-1`, where the count comes out as 2.
- **Counting different palindromes, not different positions.** Ask how many ways there are to pick five of six zeros. Let them run `example-2`.
- **Returning the full count.** Ask what the statement wants when the count is huge. Let them run `two-hundred-nines`.
- **32-bit counts in C++ or Java.** Ask how large one product can get when every digit is the same. Let them run `all-nines-long`.

## Prerequisites

- Counting how often each value has been seen, in one read.
- A two-dimensional array indexed by two digits.
- Multiplying the counts of two independent choices.
- Remainders: reducing a sum as it grows gives the same result as reducing it at the end.
