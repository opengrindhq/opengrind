## Pattern

Try each candidate from the smallest up, and test it by visiting only its multiples, with a hash set for the lookups.

## Key insight

Ask the landing spots, not the obstacles. A jump length has at most M divided by the length landing spots up to the largest obstacle M, so all the lengths together need only about M log M checks.

## Questions that lead there

1. Show `question`. Where do you land with a jump length of 1? With 2? Which of those landings is bad?
2. How would you find the smallest good length with no cleverness at all?
3. You have one length and one obstacle. How can you tell, without hopping, whether you will land on it? Show `every-division`, then step through it.
4. With 100,000 obstacles, how many divisions can one length need?
5. A jump length of 5,000 lands only twice on a line that ends at 10,000. Which is less work: checking those two spots, or dividing every obstacle?
6. How can you check quickly whether one spot holds an obstacle?
7. When can you stop hopping? Show `hops`, then step through it.
8. How many landings do all the lengths make together, if length 1 makes at most M, length 2 half of that, and length 3 a third?
9. Must the search always end? Which length is sure to work?
10. Obstacles sit at 2 and 3. Does a jump length of 2 work? Show `first-landing`, then step through it to see code that gets this wrong.

## Traps

- **Missing the first landing.** Some checks only look past the jump length itself. Let them run `equal-to-jump-trap`: that check returns 2, not 4.
- **Stopping at the largest obstacle, not past it.** Let them run `example-3`. The only obstacle is at 1, so a check that leaves out the largest position returns 1.
- **Taking the last obstacle in the list as the largest.** The list may come in any order. Let them run `unsorted`: a walk that ends at 7 never sees the obstacle at 8.
- **Halving the range of lengths.** A longer length can fail where a shorter one works. Let them run `rising`: a binary search returns 9, but 7 works too.
- **Returning the smallest position with no obstacle.** The later landings count too. Let them run `example-2`: position 1 is free, but jumps of 1 land on 6.

## Prerequisites

- Remainders, and what a multiple is.
- A hash set and its fast lookup.
- A loop inside a loop, and counting its steps.
