## Pattern

A yes or no question about one number, answered by a property that only the wanted numbers have.

## Key insight

A Fibonacci number and its two neighbours build a square of 5n² + 4 or 5n² − 4 boxes. No other number does that. So n is in the sequence exactly when one of those two values is a perfect square.

## Questions that lead there

1. Show `question`. What are the next few numbers in the sequence?
2. How would you look for n with no cleverness at all? When may you stop? Show `walk`, then step through it.
3. The walk went from 8 to 13. What does that say about 10?
4. About how many steps would 10000 take? Why so few?
5. Take the term 3. Multiply the term before it by the term after it. How far is that from 3 × 3? Now try 5, and then 8.
6. Show `wrap` one stage at a time. How many boxes are in the middle, in each strip, and in the whole square?
7. Each strip can be one box over or one box under. What two totals can the whole square have?
8. So what could you test about n, without any terms? Show `test-thirteen`, then step through it.
9. When can you be sure the answer is false? Show `test-ten`, then step through it.

## Traps

- **Calling every square number a Fibonacci number.** It is 5n² + 4 or 5n² − 4 that must be a square, not n. Ask whether 4 is in the sequence. Let them run `four`.
- **Testing only the plus value.** Ask how far 3 × 8 is from 5 × 5, and on which side. Let them run `five`.
- **Starting the walk at 1.** Ask what the first number of the sequence is. Let them run `zero`.

## Prerequisites

- Building a sequence from its last two values.
- Whole-number arithmetic, and what a square root is.
