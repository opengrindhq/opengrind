## Pattern

One pass over the list, looking up how many earlier values have the remainder this value needs.

## Key insight

Whether a sum is a multiple of `k` depends only on the two remainders. Each value needs one exact remainder from its partner, so one look at a tally of earlier remainders counts all its pairs.

## Questions that lead there

1. Show `question`. How would you count the pairs with no cleverness at all?
2. Show `every-pair`, then step through it. How many pairs does one sum settle?
3. How many pairs is that for 200,000 values?
4. Take 12 and 13 with `k = 5`. Remove every five from each. What is left, and why does only that matter?
5. A value leaves 2 when divided by 5. What must its partner leave?
6. A value is already a multiple of 5. What must its partner leave?
7. How could you know how many earlier values leave that remainder, without scanning back?
8. Show `tally`, then step through it. What does one look settle in the grid?
9. Should a value join the tally before or after its own look? What could go wrong?

## Traps

- **Looking for remainder `k`.** Ask: "Your value is a multiple of `k`. What does `k` minus its remainder give, and does any value leave that?" Let them run `zeros-only`.
- **Joining the tally before looking.** Ask: "Could a value find itself?" Let them run `zeros-only`.
- **Pairing equal remainders.** Ask: "Two values both leave 1, and `k` is 4. What does their sum leave?" Let them run `half-k-trap`.
- **A 32-bit total in C++ or Java.** Ask: "If every pair counts, how many pairs do 200,000 values make?" Let them run `same-residue-big`.

## Prerequisites

- Lists and a single pass over them.
- Remainders, and what `%` returns.
- Reading and updating a count by key in a dictionary or map.
