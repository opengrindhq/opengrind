## Pattern

A running balance (a prefix sum) with a hash map of how many times each balance came up. A condition on equal counts becomes a condition on two equal balances.

## Key insight

Add 1 for each 1 and subtract 1 for each 0, from the front of the array. A subarray is balanced exactly when the balance at its end equals the balance just before its start. So at each value, the number of balanced subarrays that end there is the number of earlier points with the same balance.

## Questions that lead there

1. Show `question`. Which subarrays here hold as many zeros as ones?
2. How would you count them all with no cleverness? Show `every-subarray`, then step through it.
3. How many subarrays do 5,000 values make? What does each check read again?
4. To know if a subarray is balanced, do you need both counts, or only their difference?
5. Add 1 for each 1 and subtract 1 for each 0. What does a balanced subarray add up to?
6. Draw the balance as a line. Show `same-height`, and step until the line comes back to an old height. What is true of the values in between?
7. Step to the fourth value. How many earlier points are this high, and how many balanced subarrays end here?
8. How could you know that number without looking back along the line? Show `one-look`, then step through it.
9. What balance do we have before the first value? If they leave it out, show `front-missing` and step through it.
10. Is it enough to remember that a balance was seen? If they say yes, show `one-each` and step through it.

## Traps

- **Forgetting the front.** Ask: "What is the balance before the first value?" Let them run `pair-whole`, then `ends-ones`.
- **Adding 1 when a balance comes back.** Ask: "How many earlier points have this balance?" Let them run `alternating-six`.
- **Adding 1 for a 0 as well.** Then the balance never comes back, and the count stays 0. Ask what a 0 should do to the line. Let them run `zeros-then-ones`.
- **Counting the balance in the table before looking it up.** Each point then matches itself, which is an empty subarray. Let them run `single-one`.

## Prerequisites

- A running sum over an array, also called a prefix sum.
- A hash map from a key to a number, with constant-time lookups on average.
