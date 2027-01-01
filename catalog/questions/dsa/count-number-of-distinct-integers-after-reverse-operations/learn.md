## Pattern

A hash set that keeps one copy of each value, filled with every number and its reverse.

## Key insight

Only which values appear matters, not how often or where. Put each number and its reverse in one set, as integers, and the set's size is the answer.

## Questions that lead there

1. Show `question`. Reverse each of these numbers by hand. What does 100 give?
2. Is that the same integer as 1, or a different one?
3. How do you take the last digit off a number using only arithmetic? How do you put it on the end of another number?
4. Show `take-digits`, then step through it. What happened to the 0 at the end of 120?
5. Now the final list is built. How would you count its different values with no extra storage? Show `first-copies`, then step through it.
6. How many comparisons could that take for 100,000 numbers?
7. When you look back for an equal number, do you care where it is, or only whether it is there?
8. Which structure answers just that? Show `into-the-set`, then step through it.
9. In that picture, why is 21 crossed out in the row of numbers?
10. Why is the size of the set exactly the answer?

## Traps

- **Keeping the reverse as text.** Ask: "Is `"01"` equal to `"1"`?" Let them run `one-and-ten`.
- **Reversing the added numbers too.** Ask which numbers the statement says to reverse. Let them run `reverse-added-numbers-once`.
- **Returning the length of the final list.** Ask what happens to a number that reads the same both ways. Let them run `single-digit`.
- **One set for the numbers and another for the reverses, with the sizes added.** Ask where 1 would be counted. Let them run `trailing-zero-pair`.

## Prerequisites

- Taking a number apart with remainder and whole division by 10.
- What a set does when you add a value it already holds.
