## Pattern

One-dimensional dynamic programming partitioning an ordered array into contiguous chunks.

## Key insight

Because the original sequence of books is immutable, every shelf holds a contiguous range of books. The optimal arrangement for the first i books depends only on where the final shelf begins and the optimal answer for the prefix before it. Scanning backward over all valid final shelf sizes provides the minimum total height.

## Questions that lead there

1. Can you reorder the books to fit more onto each shelf?
2. If book i is the last book on the current shelf, what are the possible start books for that shelf?
3. How is the height of a single shelf determined from the books placed on it?
4. How do you express the optimal height for the first i books in terms of earlier prefixes?

## Traps

- **Greedy packing.** Packing as many books as possible onto the current shelf traps tall books together. Run `greedy-pack-trap`.
- **Stopping at a taller book.** A taller book makes the shelf taller, but it can still save a whole shelf. Run `taller-book-joins`.
- **Single book edge case.** A single book must produce exactly its own height. Run `single-book-exact-fit`.

## Prerequisites

- One-dimensional dynamic programming.
- Suffix or contiguous subarray scanning.
