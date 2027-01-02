## Pattern

Dynamic programming over how many elements are used and how many subarrays are chosen, with prefix sums and one best start kept for each count.

## Key insight

A try is the sum so far at the end, plus what the start is worth: the total before it minus the sum so far there. Every later end adds the same sum to every start, so only the best start for each count is worth keeping.

## Questions that lead there

1. Show `question`. Which elements can the two subarrays cover, and which may be left out?
2. In the first example the whole array has the largest sum, 9. What happens if you take it first?
3. Think of the last chosen subarray. If it starts after the first `s` elements, what is left to solve before it?
4. So which two numbers name a smaller question? What does one box of the grid hold?
5. For one box, what are the two choices? Which starts are allowed if the last subarray ends here? Show `every-start`, then step through it.
6. How can you get the sum from any start to any end with one subtraction?
7. Look at two neighbouring rows of tries. How did each old try change? Did their order change?
8. Which part of a try depends only on the start? Work out what each start is worth.
9. If a start is behind now, can it ever win later? What is enough to remember for each count? Show `best-start`, then step through it.
10. When the end moves on by one, which new start becomes allowed?

## Traps

- **Giving an impossible box a total of 0.** Ask: "Can one element hold a subarray of length 2? Then should its box beat a real total of -6?" Let them run `equal-negatives`.
- **Letting in a start that is too close.** Ask how long the subarray is if it starts one element later than the newest allowed start. Let them run `example-4`.
- **Returning the best of all smaller counts too.** Ask whether using fewer subarrays is allowed. Let them run `fewer-is-worse`.
- **Using only subarrays of exactly the least length.** Ask whether adding one more positive element could hurt. Let them run `repeated-pattern`.
- **Taking the largest subarray first.** Ask what room is left. Let them run `repeated-pattern`.

## Prerequisites

- Prefix sums: the sum of a run as one subtraction.
- Filling a table where each box uses boxes filled earlier.
