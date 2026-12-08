## Pattern

Count the ways to reach each size, one step at a time, where each size is built from smaller sizes.

## Key insight

Every good string ends in a last block. So the number of strings of a given length is the number of strings one zero block shorter plus the number one one block shorter. Work from short lengths up to long ones, and each count is computed once.

## Questions that lead there

1. What is the last block of a good string, and what length is left before it?
2. How many ways are there to reach length 0?
3. How does the count for one length depend on the counts for shorter lengths?
4. Which lengths count toward the answer, and which do not?
5. The answer can be huge. Where should you reduce it, and why not earlier?

## Traps

- **Leaving out the lowest length.** Ask: "Is a string of length exactly low a good string?" Let them run `low-only-trap`.
- **Forgetting the modulo.** Ask: "How big can the count get for the longest strings?" Let them run `mod-wrap`.
- **Counting only one length.** Ask: "Does a string of length 1 count when high is 2?" Let them run `high-only-trap`.

## Prerequisites

- Filling an array from left to right, where each entry depends on earlier ones.
- Modular arithmetic: keeping a running total below a fixed number.
