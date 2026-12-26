## Pattern

Find what a number must look like to pass, then test for that directly. Here it is a whole square root, followed by trial division on the root.

## Key insight

Divisors come in twos that multiply to `n`. An odd count such as three needs one divisor that is its own partner: the root. Then 1, the root and `n` are the three, so nothing else may divide the root. That makes `n` the square of a prime.

## Questions that lead there

1. Show `question`. How many blue numbers are there, and what should we return for 12?
2. How would you check this with no cleverness at all? Show `every-number`, then step through it. How many tests is that for 10,000?
3. If 2 divides 12, which other divisor do you know at once? Show `pairs`, the first row only.
4. If divisors come in twos, how could the count ever be three? Show the second row.
5. Which number is its own partner, and what does that say about `n`?
6. 36 has a whole root too. Does it have three divisors? Show the third row.
7. So what must be true of the root?
8. How can we find the root by counting up, and how do we know there isn't one? Show `no-root`, then step through it.
9. Show `prime-root`, then step through it. Before each step, ask what it would mean if d divided 5.
10. Show `divided-root`. After the marks land on 36, ask whether we may return true.
11. What does the code do for 1?

## Traps

- **Accepting every whole root.** Ask: "Does 36 have only three divisors?" Let them run `perfect-square-36`.
- **Counting only the divisors up to the root.** Ask: "What is the partner of 1?" Let them run `small-divisors-9`.
- **Accepting 1.** Ask which divisors 1 has. Let them run `min-one`.

## Prerequisites

- Loops and the remainder operator.
- What a square root is.
- What a prime number is.
