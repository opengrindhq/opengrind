## Pattern

Meet in the middle: list what each half of the input can do on its own, then join the two lists with binary search.

## Key insight

Every subset is a left part plus a right part, so its sum is one left sum plus one right sum. For a fixed left sum, the right sums that fit form one block of the sorted list, so two searches count them all at once.

## Questions that lead there

1. Show `question`. What is the sum if you choose nothing? Can that subset count?
2. How would you find the answer with no cleverness at all? Show `every-subset`, then step through it.
3. Each extra value does what to the number of rows? How many is that for 30 values?
4. How many subsets do 15 values have? Could a computer list those?
5. Show `two-parts` up to the two halves. If you choose 9, -3 and 5, which part comes from each half?
6. Now show the whole grid. Is any subset missing, or there twice? How long is each side?
7. How do you list every sum of one half? Show `half-sums`, then step through it.
8. The left sum is -3 and the total must be from 2 to 6. Which partners are allowed?
9. What does sorting the right sums do to the partners that fit? Show `partners`, then step through it.
10. Do you need to look at every partner in the green block to know how many there are?
11. What happens to the two ends of the block when nothing fits? Look at left sum 9.
12. What if a partner is exactly the largest one allowed? Show `strict-high`, then step through it.
13. How many searches are there for 30 values, and how long is each one?

## Traps

- **Leaving out a total of exactly the high bound.** The search for the end of the block must go past partners equal to `high - s`. Let them run `exact-high-trap`.
- **Leaving out a total of exactly the low bound.** The search for the start must stop at a partner equal to `low - s`, not after it. Let them run `exact-low-trap`.
- **Dropping repeated sums.** A set keeps one copy, but each copy is a different subset. Let them run `four-equal`.
- **Leaving out the empty part.** Without a starting 0 in each half, no subset can come from one half alone. Let them run `example-3`, where the list is a single -7.
- **Forgetting to sort.** Binary search needs the right sums in order. Let them run `example-4`.
- **Joining the halves with two loops.** That tries every pair of sums, which is a billion again. Ask how many pairs two lists of 32,768 make.

## Prerequisites

- Listing the subsets of a small list.
- Binary search for the first item that is at least a given value.
- What doubling does: 2^15 is 32,768, and 2^30 is about a billion.
