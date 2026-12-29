## Pattern

Greedy pairing. Sort the differences into kinds, fix two at a time where one move can, and count what is left over.

## Key insight

Two positions that differ in the same way are fixed by one swap. One of each kind takes two. So the two counts alone give the answer.

## Questions that lead there

1. Show `question`. Read each position as one letter over another. In how many ways can a position differ?
2. How many letters does one swap move? So how many positions can it fix at best?
3. Take two positions that both read x over y. Which two letters would you trade? Show `make-swaps` and step through its first pair.
4. Does the same work for two positions that read y over x?
5. Now one of each kind is left. What happens if you trade a letter between them?
6. Which swap makes those two the same kind? Step to the end of `make-swaps`.
7. Did it matter where the letters stood? What is the least you need to remember?
8. How do the two counts give the number of swaps? Show `count`, then step through it.
9. How many x letters do two equal strings hold together, odd or even? Can a swap change that number? Show `odd-total`.
10. Can the total be even with only one position left over?

## Traps

- **Forgetting the leftover pair.** Halving each count and stopping there gives 0 on `one-of-each-trap`. Ask what the strings look like after 0 swaps.
- **Halving the total.** That gives 1 on `one-of-each-trap`, where the answer is 2. Ask them to name the one swap that fixes both positions.
- **Returning -1 when either count is odd.** That gives -1 on `one-of-each-trap`. Ask what turning one position over does to its kind.
- **No check for an odd total.** The formula then gives 2 on `one-letter-differs`, where nothing can help. Ask how many x letters there are.

## Prerequisites

- Walking two strings by the same position.
- Whole-number division and remainders.
- Saying why a greedy step is safe, at least informally.
