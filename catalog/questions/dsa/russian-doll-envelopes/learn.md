## Pattern

Sort on one side so that the other side becomes a plain sequence to search. Then find the longest run in that sequence that only goes up.

## Key insight

After sorting by width, an envelope can only sit inside one that came before it. The nest is then a run of heights that strictly rise. Two envelopes with the same width can never nest, so when widths tie, sort heights in descending order. That way a tied envelope can never extend a run that started with its twin.

The longest run is found with a list of the smallest possible last height for each run length. Each new height replaces one entry in that list, found by binary search, so the list stays sorted.

## Questions that lead there

1. Once the envelopes are sorted by width, which envelopes could sit inside a given one?
2. Why must two envelopes of equal width never count as a nest? What would sorting heights in ascending order allow?
3. If you know the longest nest that ends at each envelope, how do you get the answer?
4. For a run of a given length, does it matter which height ends it, or only how small that height is?
5. When a new height arrives, where does it fit in the list of smallest last heights?

## Traps

- **Equal widths, heights ascending.** Two envelopes with the same width get chained. Let them run `same-width-trap`.
- **Equal heights allowed.** Envelopes with the same height are not strictly smaller. Let them run `equal-box-trap`.
- **Only checking the first envelope.** The best nest can start and end anywhere in the sorted list. Ask where the longest run can finish. Let them run `best-in-middle`.

## Prerequisites

- Sorting with a custom order.
- Binary search for the first value that is not smaller than a target.
- Dynamic programming over a sequence.
