## Pattern

Add up a grid of pairs one binary place at a time. In one place, the pairs that differ are counted by two products, and the ones in each range by a prefix count.

## Key insight

XOR has a 1 in a place only when one number has a 1 there and the other has a 0. So `a_ones × c_zeros + a_zeros × c_ones` pairs differ in that place, and each adds the value of the place. No pair is ever visited.

## Questions that lead there

1. Show `question`. How many pairs are there, and what do we want from them?
2. How would you get the sum with no cleverness at all? Show `every-pair`, then step through it.
3. In that picture, when is a place orange, and how much does it add to the total?
4. How many pairs is that when each range holds 5,000 numbers?
5. We added the orange digits one pair at a time. In what other order could we add them?
6. Look at one place only. Which `i` differ from a `j` that has a 1 there? Which differ from a `j` that has a 0?
7. So how many pairs differ there, using only counts? Show `place-by-place`, then step through the places up to 4.
8. What happens in the 8s place and above, and why does the loop stop at 4096?
9. How do you count the ones in a range without walking it? Write the 2s digit of 0, 1, 2, 3 and on. What repeats?
10. Show `count-ones`, then step through it. Why do we take away the numbers below `a`?

## Traps

- **Stopping one place too early.** Ask: "What is the largest place that a number up to 5000 can use?" Let them run `high-bit-only`.
- **Taking the first number of the range away too.** The lower count must stop one below it. Ask which numbers are left after the subtraction. Let them run `single-pair-far`.
- **Counting only one of the two products.** The 1 can be in the first number or in the second. Let them run `example-1`: with one product it gives 3, not 6.
- **Forgetting that the first numbers left over are zeros.** Ask what the digits look like at the start of a group. Let them run `example-2`.

## Prerequisites

- Binary digits, and what each place is worth.
- What XOR of two numbers gives.
- Counting how many numbers are in a range with both ends included.
