## Pattern

Counting by parity: replace each value with whether its count of 1s is even or odd, then multiply the counts.

## Key insight

XOR removes 1s only in pairs. So the result's count of 1s is even exactly when the three values' counts add up to an even number.

## Questions that lead there

1. Show `question`. How would you check one triplet?
2. How would you get the answer with no cleverness at all? Show `every-triple`, then step through it.
3. How many triplets is that for three arrays of 2,000 values?
4. What does XOR do with two 1s in the same column?
5. Show `cancel`, then step through it. How many 1s can disappear at a time?
6. So what do you need to know about each value to tell whether the result's count is even?
7. Show `counts`, then step through it. What is left of an array after one pass?
8. Two values from different arrays have odd counts and the third has an even one. Does that triplet count?
9. How many ways are there to pick one side from each array, and how many triplets does each give? Show `groups`, then step through it.

## Traps

- **Counting only triplets where all three counts are even.** Ask what two odd numbers add up to. Let them run `all-even-trap`.
- **Using whether the value itself is even.** The number 3 is odd but has two 1s. Let them run `repeated-values`.
- **Dropping repeated values,** for example with a set. Picks are told apart by index. Let them run `zero-values`.
- **A 32-bit total.** Ask how many triplets three arrays of 2,000 values make. Let them run `random-row`.
- **Looking at only the low 16 binary digits.** Values go up to 10^9. Let them run `wide-spread`.

## Prerequisites

- Writing a number in binary, and XOR on single binary digits.
- Counting choices by multiplying: 2 ways, then 3 ways, makes 6.
