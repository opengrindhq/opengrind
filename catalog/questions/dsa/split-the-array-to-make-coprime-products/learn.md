## Pattern

Turn each prime into a stretch of cuts it blocks, then count the stretches over each cut with a difference array.

## Key insight

Two products share a factor above 1 only when one prime divides a value on each side. So a prime blocks exactly the cuts from its first index up to the one before its last.

## Questions that lead there

1. Show `question`. For each row, do the two products share a factor above 1?
2. How would you check one cut directly? Show `try-each-cut`, then step through it.
3. How long do those products get with 10,000 values of up to a million?
4. Look at the shared factors 2, 6 and 3 in that picture. Which primes are they built from?
5. If 2 divides a product, what do you know about the values multiplied?
6. So what do you need to remember about each prime? Show `first-and-last`, then step through it.
7. The prime 2 is first at index 0 and last at index 2. Which cuts leave a 2 on both sides?
8. How can you record a long stretch of blocked cuts with only two writes? Show `block-cuts`, then step through it.
9. How do you get the number of primes that block each cut from those writes? Show `first-open-cut`, then step through it.
10. Does a prime block the cut just after its last value? Show `one-cut-too-far`, then step through it.

## Traps

- **Blocking the cut after a prime's last value.** Ask: "What is on the right of that cut?" Let them run `shared-last`: the count stays at 1 and the good cut after index 1 is missed.
- **Comparing only the two values next to the cut.** The shared prime may be further away. Let them run `example-1`: 6 and 5 share nothing, but the 10 further right shares 2 with the 6.
- **Dropping the prime left over after factoring.** For the value 2, even the first try is too big, as 2 × 2 is above 2. So 2 itself is what is left. Let them run `pair-shared`.
- **Checking a cut after the last value.** There is no such cut. Let them run `single-value`, where the answer is -1.
- **Keeping the products in 64-bit numbers.** They overflow, and what is left of them says nothing about the real factors. Let them run `big-odd-max`.

## Prerequisites

- Primes, and breaking a number into primes by trying divisors up to its square root.
- The greatest common divisor of two numbers.
- A map from a key to an index.
- A running sum over a list.
