## Pattern

Sparse representation: store only the entries that aren't zero, each with its position, and let every later call visit just those.

## Key insight

A zero in the stored vector makes its product zero, whatever the other vector holds, so it can be left out. Each value that stays needs its position, because the position says which number of the other vector it meets.

## Questions that lead there

1. Show `question`. How would you work out the dot product by hand?
2. Now `nums` has 100,000 numbers and only 100 aren't zero. How many of those multiplications can change the sum?
3. Look at position 1 of `nums`. Could any `vec` make that position count?
4. So what can we leave out when the object is made, before we have seen any `vec`? Show `keep`, then step through it.
5. Why does each entry hold two numbers and not one?
6. A call arrives with `vec`. Which of its numbers do we need to read? Show `multiply`, then step through it.
7. The first entry's product was 0. Did we store something we shouldn't have?
8. Another call comes, with a different `vec`. What has to be rebuilt? Show `again`, then step through it.
9. What does one call cost now, and how much space does the object take?

## Traps

- **Keeping values without positions.** Ask: "Which number of vec does this 8 belong with?" Let them run `rank-trap`, then show the no-positions picture and step through it.
- **Assuming both vectors hold a value at the same places.** Someone who also turns vec into a lookup of its nonzero values may read a position that isn't in it. Ask what vec holds at position 0 in `rank-trap-two`.
- **Keeping the total on the object.** If it isn't set back to 0, the second call starts from the first call's answer. Let them run `reused-object`.
- **Storing the whole list.** The answers are right, so no test fails. Ask how much space a vector with 100 nonzero numbers takes.

## Prerequisites

- Lists and reading a list by position.
- Writing a class with a constructor and a method.
