## Pattern

Sort first, so that the best pair must be two neighbours. Then one pass checks them all.

## Key insight

Take three numbers in increasing order. In the first place where the outer two differ, the middle one matches one of them. That closer pair has the smaller XOR, so only neighbours are needed.

## Questions that lead there

1. Show `question`. When does the XOR of two numbers have a 1 in a place?
2. Which places should two numbers agree in, if their XOR is to be small?
3. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 100,000 numbers?
5. What if each number is checked with the next one only? Show `input-order`, then step through it. Which pair did it never look at?
6. Now take three numbers in increasing order. Show `middle-number` at its first stage. Could the outer two have the smallest XOR of the three pairs?
7. Show the next stage. What is in the orange place of the outer pair's XOR?
8. Which outer number does the middle one agree with there? Show the last stage. What does that say about the outer pair?
9. So which pairs are still worth checking in a sorted list? Show `neighbours`, then step through it.
10. Why is the rest of the row crossed out at each step?

## Traps

- **Checking neighbours without sorting.** The best pair can be far apart in the list. Let them run `unsorted-trap`: it gives 17 instead of 1.
- **Choosing the two numbers with the smallest difference.** 7 and 8 are one apart, but their XOR is 15. Let them run `example-4`: it gives 15 instead of 2.
- **Removing repeated numbers.** Two equal numbers at different positions make a pair with XOR 0. Let them run `example-2`: it gives 19 instead of 0.
- **Pairing a number with itself.** That always gives 0. Let them run `example-3`, where the answer is 2.
- **Starting the smallest value at 0.** Nothing can beat it. Let them run `example-3` again and ask what the starting value should be.

## Prerequisites

- Reading a number in binary, and what XOR does to each place.
- Sorting a list, and that it costs O(n log n).
