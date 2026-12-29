## Pattern

Two step sizes, and the largest total they can't reach. Sort the totals by their remainder after dividing by one step, and find where each remainder starts.

## Key insight

Adding `first` never changes the remainder. So each remainder is out of reach only until the first multiple of `second` that has it. The last remainder is reached by `first - 1` copies of `second`, and the answer is one `first` before that.

## Questions that lead there

1. Show `question`. How do you make 8 from 3 and 5? Why can't you make 4?
2. Suppose 8 can be made. What must be true of what is left when you take the last item away?
3. How would you decide every price in order? Show `in-order`, then step through it as far as 7.
4. When is it safe to stop? If 8, 9 and 10 can be made, what about 11, 12 and 13? Step to the end.
5. Would stopping at the sum of the two prices be enough? Show `too-early`, then step through it.
6. Two primes near 10,000 give almost 100 million prices. So look for a pattern in smaller prices, 7 and 5. What stays the same about a price when you add 7 to it?
7. Write the prices in rows, 7 apart. Show `each-row` at its start. Which row is all green already, and why?
8. Where does the first 5 land? What does that say about the rest of its row? Step through it, and ask for the next row before each step.
9. Why does a row never get two of these multiples of 5?
10. Which row starts last, and how many copies of 5 did it take? Show `by-formula`, then step through it.

## Traps

- **Stopping at the sum.** Ask what makes them sure nothing above it is missing. Let them run `three-and-seven`: the answer is 11, and this returns 8.
- **Stopping at the first green price after a gap.** Ask how many in a row it takes. Let them run `example-1`: 3 can be made, but 4 and 7 can't. Stopping at 3 returns 2.
- **Returning the start itself.** Ask whether the price in the blue box can be made. Let them run `example-4`: 30 can be made, and the answer is 23.
- **Subtracting only one of the primes.** Ask which row the product is in. Let them run `example-3`: 6 − 3 = 3 can be made, and the answer is 1.

## Prerequisites

- The remainder after dividing by a number.
- What a prime number is.
- Filling a list from its smallest case up.
