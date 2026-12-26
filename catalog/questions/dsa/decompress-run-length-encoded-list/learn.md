## Pattern

Walk a list in pairs, and build the answer by adding to its end.

## Key insight

The pairs come in the same order as their copies in the answer. When we reach a pair, everything before it is already written, so its copies go at the end.

## Questions that lead there

1. Show `question`. In each pair, which number is the count and which is the value?
2. How many numbers will the answer have? Which numbers of the list tell you that?
3. Suppose we want only the number at position 5 of the answer. How could you find it from the pairs?
4. Doing that for every position reads the first pairs again and again. What do we already know when we reach a pair in order?
5. Show `expand`, then step through it. Before each step, ask at which position the new copies start.
6. At the second step, could a later pair still move these copies? Why not?
7. If the same value is in two pairs, do their copies belong together? Show `merge-equal`, step to the third step, and ask what the totals no longer say.

## Traps

- **Adding up the copies of each value.** Ask where the copies of the last pair went. Let them run `repeat-value-trap`: the 3 comes out last instead of second.
- **Sorting the answer.** Ask what the statement says about order. Let them run `typical-mix`: the 9 moves behind the 8s.
- **Swapping the count and the value.** Ask which number of a pair comes first. Let them run `swap-roles-trap`: the 4 comes out first instead of last.
- **Moving on by one number instead of one pair.** Then a value is read as the next count. Let them run `example-1`: it writes extra 1s, or stops with an index error at the last number.

## Prerequisites

- Reading a list by position, with a loop.
- Adding to the end of a list.
