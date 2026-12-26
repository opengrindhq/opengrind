## Pattern

Adding place by place from the right, with one carry going from each place to the next.

## Key insight

A 1 in the next place to the left counts as -2 in this place. So a total of 2 carries -1, and a total of -1 writes 1 and carries 1. The carry is always -1, 0 or 1.

## Questions that lead there

1. Show `question`. What is each of these two numbers worth?
2. What does turning the arrays into integers cost when they have 1,000 digits?
3. How do you add two numbers on paper? Which place comes first, and why?
4. Both digits in the last place are 1, so the total is 2. Which digit can you write there?
5. What is a 1 worth in the next place to the left? So what must go there to count as 2 in this place?
6. Show `places`, then step through its first two steps. What did the carry do to the second total?
7. What if you carried 1 there, as in base two? Show `wrong-sign`, then step through it.
8. Go back to `places`. Both arrays have ended, and a carry of -1 is waiting. The total is -1. What can you write, and what puts it right? Step through the rest.
9. Which totals can a place ever have? Show `totals`, then step through it.
10. The digits came out from right to left. What is left to do before you return them?

## Traps

- **Carrying 1 when the total is 2.** Ask what a 1 is worth in the next place. Let them run `double-carry`.
- **A remainder of -1.** Ask what `-1 % 2` gives in their language. Let them run `example-3`.
- **Losing the last carry.** Ask whether the answer can be longer than both arrays. Let them run `one-and-one`.
- **Leading zeros.** Ask what the loop writes when the two numbers cancel. Let them run `cancels-to-zero`.
- **Stopping at the shorter array.** Ask what happens to the digits left in the longer one. Let them run `example-1`.

## Prerequisites

- Adding numbers on paper with a carry.
- Place value: what a digit is worth in its place.
- Reading an array by position, from its end.
- The remainder of dividing by two, for negative numbers too.
