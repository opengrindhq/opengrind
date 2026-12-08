## Pattern

Search over sets of positions in order of size, judging each position by the pairs of strings it tells apart.

## Key insight

A position only helps the pairs of strings it tells apart. After some positions, the pairs still left untold are all that matter. Each new position can only shrink that set, so the answer is the fewest positions that empty it. Trying every position from every reached set, one size at a time, finds that fewest count.

## Questions that lead there

1. With 10 strings, how many pairs must be told apart?
2. If you check one position, which pairs does it tell apart? Which pairs remain?
3. Does the order you check positions in change what remains?
4. Could a position you chose early become useless after a later choice?
5. For three strings, how few positions could possibly work? Can you show one position is never enough?
6. When can you stop searching?

## Traps

- **Keeping every position that helps.** Ask: once you keep a position, does a later one ever make it unnecessary? Let them run `first-fit-trap`.
- **Counting codes.** Ask: can one position split four strings into four groups? Let them run `log-trap`.

## Prerequisites

- Bit operations on integers.
- Breadth-first search over states.
- Thinking about pairs of items and which pairs a test separates.
