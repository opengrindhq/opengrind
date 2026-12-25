## Pattern

Running extremes: when only the largest few values can matter, keep those in slots and read the list once.

## Key insight

Every value is at least 1, so it is zero or more after subtracting one. Swapping in a larger value then never makes the product smaller. So no pair beats the two largest values.

## Questions that lead there

1. Show `question`. Which two positions would you choose, and what product do they make?
2. How would you be sure, with no cleverness at all? Show `every-pair`, then step through it.
3. Four values made six pairs. About how many pairs do 500 values make?
4. Show `swap-up` up to the poor pair. What happens to the product if we swap 2 for a larger value?
5. Step to the first swap. Which side of the product stayed, and which side grew?
6. Could a swap to a larger value ever make the product smaller? What is the smallest a value can be after subtracting one?
7. Step to the end of `swap-up`. When is there no swap left to make?
8. How could you find those two values without putting the whole list in order?
9. Show `keep-two`, then step through it. When 9 arrives, where does the 6 go?
10. What does the orange line mean, and can it ever drop?

## Traps

- **Losing the old largest value.** Ask: "When a larger value arrives, where does the old best go?" Let them run `small-then-large`.
- **Refusing a second copy of the largest value.** Ask: "The largest value shows up twice. Can both copies be used?" Let them run `duplicate-max`.
- **Pairing a position with itself.** Ask: "Can one position stand in for both values?" Let them run `wide-values`.
- **Subtracting one from the product, not from each value.** Ask: "What do you subtract from, and when?" Let them run `example-1`.

## Prerequisites

- Reading a list once while keeping a best value so far.
- Sorting a list and reading its end.
