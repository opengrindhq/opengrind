## Pattern

One pass over neighbouring pairs, stopping at the first pair that breaks the rule.

## Key insight

The sum of two numbers is odd exactly when one is even and the other is odd. So one addition tests a pair, and the array is special when no neighbouring pair has an even sum. Nothing needs to be stored.

## Questions that lead there

1. Show `question`. Which pairs does the rule talk about, and does each one pass?
2. Does the rule say anything about two numbers that are not neighbours?
3. How could you write down whether each number is even or odd, and then compare? Show `remainders`, then step through it.
4. What does that second list cost? Do you need it to test one pair?
5. Think of each number as counters packed two to a box. When you add two numbers, when is a counter left alone? Show `leftovers`, then step through it.
6. So what does an even sum tell you about a pair? Show `sums`, then step through it.
7. Why is it safe to stop at the first bad pair? Why is it not safe to stop at the first fine one?
8. Does the first number have to be even? Show `odd-start`, then step through it.
9. What does your loop do when the array holds one number?

## Traps

- **Expecting the first number to be even.** Ask: "Does the rule compare a number with its index, or with its neighbour?" Let them run `odd-start-trap`.
- **Testing only the first pair.** Ask: "Can a later pair still be bad?" Let them run `late-break-trap`.
- **Returning true at the first fine pair.** Ask: "What do you know about the pairs you haven't tested?" Let them run `late-break-trap`.
- **Reading past the end.** Ask: "What is the last index that still has a number before it?" Let them run `single-even`, which has no pairs at all.

## Prerequisites

- Even and odd numbers, and the remainder after dividing by two.
- A loop over the indices of an array.
