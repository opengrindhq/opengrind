## Pattern

Greedy state minimization combined with prime precomputation and binary search.

## Key insight

To make an array strictly increasing, each element should be as small as possible while still exceeding the previous element. Making an element smaller strictly expands the range of valid choices for all subsequent elements. For an element x and previous value prev, we want the largest prime p strictly less than x - prev.

## Questions that lead there

1. If you process the array left to right, what choice at the current element gives subsequent elements the most freedom?
2. To make x as small as possible while ensuring x - p > prev, what inequality must prime p satisfy?
3. What is the upper bound on values in nums, and how many primes exist below it?
4. How can you quickly find the largest prime satisfying an upper bound?

## Traps

- **Skipping subtractions when already increasing.** Leaving an element large can block later elements even if it currently exceeds the previous one. Test: `decreasing-fixable`.
- **Subtracting small primes.** Choosing a small prime leaves the current value too large to accommodate future elements. Test: `counterexample-smallest-prime`.
- **Assuming duplicates are always fixable.** A pair of equal values can be fixed only if the second one can stay above the first after the first is lowered. With 1 and 1 no prime is below either value, so nothing can change. Test: `two-equal-ones`.
- **Chained duplicates.** In a run of identical numbers each copy must end strictly above the one before it, and the room shrinks every time. For four 4s the copies become 1, 2, 4 and then the last one has nowhere to go. Test: `all-equal-fail`.

## Prerequisites

- Sieve of Eratosthenes.
- Binary search for floor / lower bound in a sorted list.
- Greedy exchange argument.
