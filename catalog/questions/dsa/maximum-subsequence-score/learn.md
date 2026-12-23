## Pattern

Sort by one list, and keep the best k values of the other list in a bounded heap while you sweep.

## Key insight

Walk from the largest nums2 value down and let the current one be the limit. Every position passed stays allowed, so the best sum is always the k largest nums1 values so far. A heap keeps those k by dropping its smallest.

## Questions that lead there

1. Show `question`. What two things decide a score, and how can they pull against each other?
2. Suppose the smallest nums2 value you accept is fixed. Which positions may you choose from?
3. Among those, which k nums1 values give the biggest sum? Show `each-limit`, then step through it.
4. Why does the best choice always turn up when every position sets the limit once?
5. What is done again and again there, and what does it cost for 100,000 positions?
6. If the limit goes down, does any allowed position stop being allowed?
7. So in what order would you take the positions? Show `falling-limit`, then step through it.
8. When you hold one value too many, which one leaves, and why can it never be needed again?
9. What if the value that leaves is the one that just joined? Is that step's score too high or too low?

## Traps

- **Taking the largest nums1 values.** Ask: "What is the smallest nums2 value among them, and what does it do to the score?" Let them run `single-pick`.
- **Scoring before k values are held.** Ask: "How many positions are you choosing when you score?" Let them run `zero-weight`.
- **Forgetting the total.** When a value leaves the heap, it leaves the running total too. Ask what the total should be after each drop on `example-4`.

## Prerequisites

- Sorting a list of positions by a key.
- Heaps, in particular keeping the k largest values.
- Running totals that go up and down as values enter and leave.
