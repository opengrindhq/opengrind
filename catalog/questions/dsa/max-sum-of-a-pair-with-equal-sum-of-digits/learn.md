## Pattern

Bucket the values by a key, then keep only the best few in each bucket.

## Key insight

Two numbers can pair only when their digit sums match. Inside one digit-sum group, the best pair is always made of the two largest numbers. So a group only needs its top two, and every other number can be dropped as soon as it falls out of that top two.

## Questions that lead there

1. Two numbers can pair only with a partner of the same digit sum. How many pairs does the brute force check for 100,000 numbers?
2. Take one digit sum. Which two numbers from that group give the biggest total?
3. If you see a new number, do you need to remember every earlier number with its digit sum?
4. What is the least you must remember for each group, and when can you forget the rest?

## Traps

- **Keeping only the first number for each sum.** Ask whether the first number is always the largest. Let them run `first-seen-trap`.
- **Looking only at the two largest numbers in the row.** Ask what happens when those two have different digit sums. Let them run `top-two-trap`.
- **Pairing a number with itself.** Ask whether a single number can be its own partner. Let them run `lone-number`.
- **Forgetting the -1 case.** Ask what the answer is when no two numbers share a digit sum. Let them run `two-different`.

## Prerequisites

- Arrays and a single pass over them.
- Hash maps keyed by a computed value.
- Computing a digit sum with a loop of division and remainder by 10.
