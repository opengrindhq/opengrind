## Pattern

Several sorted lists become one sorted list. Keep the front value of each list in a heap, and always take the smallest front.

## Key insight

Every row is sorted, so the smallest value not yet output sits at the front of some row. A heap with one front value per row finds it in log n steps. When that value is output, the next value from the same row takes its place.

## Questions that lead there

1. Each row is sorted. Where can the smallest value of the whole matrix be?
2. If you could see only the first value of each row, which one should go out first?
3. After it goes out, which value becomes a candidate, and from which row?
4. How many candidates are waiting at any one time?
5. What does one step cost, and how many steps are there in total?

## Traps

- **Reading row by row.** Ask whether a later row can start with a smaller value than the first row ends with. Let them run `rows-interleave`.
- **Trusting the first row.** Ask which row the second output value comes from. Let them run `rows-interleave-2`.
- **Forgetting refills.** Ask what the heap should hold after the smallest value leaves its row. Let them run `rows-interleave-2`.

## Prerequisites

- Merging two sorted lists.
- Heaps, where the smallest item comes out first.
- Reading a matrix by its row and column index.
