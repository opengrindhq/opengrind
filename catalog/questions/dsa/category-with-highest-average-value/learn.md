## Pattern

Group by key in one pass: keep a total and a row count for each category, then compare the finished averages.

## Key insight

An average is a total over a count, so those two numbers are all a category needs. One read of the table can keep both for every category at once.

## Questions that lead there

1. Show `question`. Which category has the biggest total? Is that the same as the highest average?
2. How would you work out the average for `tea` by hand? Which rows do you read, and what do you write down?
3. Show `reread`, then step to the third row. What work is being done again?
4. How many reads is that for 100,000 rows?
5. Each row belongs to one category. What could you keep for each category so that one read is enough?
6. Show `read-once`, then step through it. After the first row `tea` averages 7. Could you name a winner yet?
7. Now every total and count is known. How can you compare 12 over 3 rows with 10 over 2 rows, without dividing?
8. Show `compare-averages`, then step through it. What does each product mean?
9. `jam` and `soup` come out equal. Which one should stay, and what in the code decides it?
10. What does all this cost in time and space?

## Traps

- **Comparing totals.** Ask whether many small numbers can add up to more than one large number. Let them run `sum-trap`.
- **Integer division.** Ask what 3 / 2 gives in C++ or Java, and what happens to 1 against 1.5. Let them run `fraction-gap`.
- **Letting a tie replace the best.** Ask which category wins when the averages are equal. Let them run `zero-tie`.
- **Starting the best average at 0.** Ask what happens when every average is negative. Let them run `two-negative`.
- **Picking the winner while reading.** Ask whether a leading average can drop later. Let them run `example-4`, where `tea` leads after the first row.
- **Multiplying by its own count.** Ask which count each total should be multiplied by. Let them run `sum-trap`.
- **Products in 32 bits.** Ask how large a total times a count can get. The tests may still pass without 64-bit numbers, so raise it yourself.

## Prerequisites

- Hash maps: looking up, adding and changing an entry by its key.
- Comparing two fractions.
- Keeping a running maximum in a loop.
