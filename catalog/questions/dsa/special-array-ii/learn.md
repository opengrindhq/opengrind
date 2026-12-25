## Pattern

Prefix sums over neighbouring pairs: store how many bad pairs end by each index, then answer any range as one count minus another.

## Key insight

A pair is bad because of its own two numbers, whatever the query, so test each pair once and keep a running count. The count at the right end minus the count at the left end is the number of bad pairs inside the range.

## Questions that lead there

1. Show `question`. What does it take to spoil a range?
2. How would you answer one query with no cleverness? Show `every-pair`, then step through the first line.
3. Step through the other lines. Which columns are marked more than once, and what does that tell you?
4. How many tests is that for 100,000 long queries on 100,000 numbers?
5. Suppose each pair is tested only once. What could you store so that a query searches nothing? Show `build`, then step through it.
6. Take the count at index 3. Which pairs does it cover?
7. For the query from 1 to 4, which count covers every pair in the range? What else could it cover that you don't want?
8. Which stored count holds exactly that extra part? Show `subtract`, then step through it.
9. In the last query, the bad pair ends at the range's first index. Is it inside the range?
10. What if you take away the count before the left end? Show `one-too-early`, then step through it.
11. What happens when a query covers a single number?

## Traps

- **Checking only the ends.** Ask: "Can two even numbers sit side by side in a range whose ends differ?" Let them run `ends-differ-middle-bad`.
- **Checking the whole array.** Ask: "Should a bad pair after the range change its answer?" Let them run `bad-pair-outside-range`.
- **Missing the first pair.** Ask: "Is the pair that joins the range's first two numbers counted?" Taking away the count one index too late drops it. Let them run `equal-pair`.
- **Counting the pair before the range.** Ask: "Does the pair that ends at the range's first index belong to it?" Let them run `bad-pair-in-middle`.

## Prerequisites

- Arrays and a single pass over them.
- Telling even numbers from odd ones with a remainder.
- Ranges with both ends included.
