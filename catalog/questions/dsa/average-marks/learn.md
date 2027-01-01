## Pattern

Direct calculation: one pass over the test cases, with one sum and one division for each.

## Key insight

An average is an equal share of the total. Count the full rounds of 3 in the total, and drop the 1 or 2 points that may be left over.

## Questions that lead there

1. Show `question`. What do you need from one row before you can find its average?
2. If the three marks had to be equal, with the same total, how would you share the points out?
3. Show `deal-rounds`, then step through it. When does the dealing have to stop?
4. Two points are left over. Why can't the answer go up by one?
5. How many rounds would a total of 300 take? What single step counts them all at once?
6. Show `divide-once`, then step through it. Why is the last row 33 and not 34?
7. What would go wrong if you rounded instead? Show `rounds-up`, then step through it.
8. Would dividing each mark first give the same answer? Try 1, 2 and 3.
9. How do you join the letter and the number, and keep the order?

## Traps

- **Rounding to the nearest whole number.** Ask: "Are there enough points to give every share one more?" Let them run `rounds-up-trap`.
- **Dividing each mark before adding.** Ask what is lost from each mark. Let them run `rising`.
- **Keeping the decimals.** In Python and JavaScript, `/` gives 7.67 for a total of 23. Ask what the string should hold. Let them run `rounds-up-trap`.
- **Stopping the dealing too early.** A loop that runs only while more than 3 points are left misses the last round. Let them run `rising`, where the total is 6.

## Prerequisites

- Looping over two lists with one index.
- Joining a letter and a number into a string.
