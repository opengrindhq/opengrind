## Pattern

Compare and swap values a fixed distance apart, then shrink the distance until neighbours are compared.

## Key insight

After a pass with gap g, no two values g or more apart are out of order. Each new gap is at least half the last one, so a single pass is enough each time, and gap 1 finishes the job.

## Questions that lead there

1. Show `question`. Which values must end up in the first array? Where are they now?
2. With a spare array, how would you merge these? What goes wrong if you write straight into the first array?
3. Where can the smallest value left be, at any moment? Show `slide`, then step through it. Ask before each step whether the purple value has to move.
4. How many slides could that be with 20,000 values in each array?
5. Could you compare only values at matching positions? Show `same-index`, then step through it. Which value was never compared with the 3?
6. Sliding moves a value one place at a time. How could one swap carry it much further?
7. Show `gap-walk` at the start. Read the two arrays as one row. Which array is position 3 in, and at which index?
8. Step through `gap-walk`. After the pass with a gap of 3, which pairs can still be out of order?
9. The last pass looks at each pair of neighbours only once. Why is that enough here? Show `passes`, and ask how long the mixed stretch is before each step.
10. Show `fold` up to the two lines. Which columns will swap? Which line must end up with one colour?
11. How many passes are there for 40,000 values?

## Traps

- **Comparing matching positions only.** Ask: "What happens to a small value when no big value sits at the same position?" Let them run `same-index-trap`.
- **Swapping without the slide.** Ask: "Is the front of the second array still its smallest value?" Let them run `example-2`.
- **Stopping at a gap of 2.** Ask: "Which pairs has nobody compared yet?" Let them run `example-2`.
- **Rounding the gap down.** Ask: "After a gap of 3, how long can the mixed stretch be, and can a gap of 1 fix that in one pass?" Let them run `interleaved`.
- **A loop that never ends.** Ask: "What is half of 1, rounded up?" Any test shows it.
- **Reading past the end of the first array.** Ask which array a position belongs to, and what to subtract from it.

## Prerequisites

- Swapping two values in an array.
- Merging two sorted arrays with a spare array.
- Halving: how many times a number can be halved before it reaches 1.
