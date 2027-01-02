## Pattern

Two small tools for the integers 1 to `n`. Pair a sum with itself backwards, so every column is equal. Build a product one number at a time, and keep only its remainder.

## Key insight

Written forwards and backwards, each column of the row adds up to `n + 1`, so the sum is half of `n` such columns. For the product, whole copies of the modulus stay whole copies when you multiply. They never change the remainder, so they can be thrown away at once.

## Questions that lead there

1. Show `question`. What are the two answers for `n = 3`?
2. How would you get the sum with no cleverness at all? How many additions is that for `n = 10000`?
3. Show the first row of `turned-row`. Why is it awkward to add in one go?
4. Show the row backwards. Do the two rows have the same sum? Why?
5. Step to the first column, then one column right. What goes up, and what goes down?
6. So what do all the columns hold together, and how much of that is one row?
7. Now the product. About how large is it for `n = 13`? And for `n = 10000`?
8. Show the boxes of `whole-fives`, then step through it. Which boxes can't change the remainder?
9. What does that let you do to the product before the next number comes in?
10. Show `keep-it-small`, then step through it. How large can a blue number get?
11. Show `short-modulus`, then step through it. Why do both codes agree for every `n` up to 12?
12. Which value is larger, `full` or `product`? Which type must hold it?

## Traps

- **The wrong modulus.** Ask: "What exactly does the statement divide by?" Let them run `factorial-13`, where 1,000,000,000 gives 227,020,800, not 227,020,758.
- **A 32-bit product.** Ask: "How large is the number just before you take the remainder?" Let them run `factorial-13`, where it is about 6.2 billion.
- **Minus instead of plus in the sum.** Ask: "What does the first column add up to?" Let them run `example-1`, where n times n minus 1, halved, gives 10, not 15.
- **Stopping one number early.** Ask: "Does your loop multiply by n itself?" Let them run `example-2`, where leaving out 6 gives 120, not 720.

## Prerequisites

- A loop over a range of integers, including a range that is empty.
- Whole-number division and its remainder.
- How large a value a 32-bit and a 64-bit integer can hold.
