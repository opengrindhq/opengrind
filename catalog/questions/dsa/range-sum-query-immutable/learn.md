## Pattern

Do the expensive work once, store partial results, and answer each range question with a subtraction.

## Key insight

The array never changes, so a total that starts at the first number and reaches any point can be stored. The sum of a range is then the total at its end minus the total just before its start. The total before the first number is zero, and it has to be there for a range that starts at index 0.

## Questions that lead there

1. If the same range is asked about 10,000 times, what does looping each time cost?
2. What could you compute once, when the object is built?
3. If you know the sum up to index 5 and the sum up to index 2, what is the sum from index 3 to index 5?
4. What is the sum before index 0? Is that a value you have stored?
5. Which total includes the number at the right end of the range?

## Traps

- **Starting from index 0.** Let them run `from-the-start-trap`. Ask what the lookup before index 0 gives.
- **Leaving out the right end.** Let them run `one-large-negative`. Ask whether the last number in the range is in the difference.

## Prerequisites

- Arrays and index arithmetic.
- Looping over a list once to build a second list.
