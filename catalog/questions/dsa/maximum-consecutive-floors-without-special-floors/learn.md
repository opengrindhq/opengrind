## Pattern

Sort the blocked positions, then measure the gaps between neighbours, with a sentinel at each end of the range.

## Key insight

Once the special floors are in order, every run of plain floors lies between two neighbours. Its length is one subtraction, however tall the run is.

## Questions that lead there

1. Show `question`. Which floors are plain, and where is the longest run of them?
2. How would you find it with no cleverness at all? Show `every-floor`, then step through it.
3. How many steps is that when the building has a billion floors and one special floor?
4. Show `bounds` up to the plain runs. What stops each run from being longer?
5. Two of the runs have a special floor on one side only. What could we pretend, so that they look like the middle one? Now show the extra floors.
6. If the special floors on either side of a run are 5 and 9, how many plain floors lie between them? Why isn't it 4?
7. The list is in no particular order. How do we find which two special floors are neighbours in the building?
8. Show `measure`, then step through it. Why can we be sure that every floor between `prev` and `cur` is plain?
9. What does the cost depend on now?

## Traps

- **Forgetting the two ends.** Measuring only between real special floors loses the runs at the bottom and the top. Let them run `example-2`, where the only special floor is 2.
- **Counting the special floor as plain.** `cur - prev` is one too many. Let them run `example-3`, where the only floor is special and the answer must be 0.
- **Measuring in the order given.** Ask whether another special floor could lie between those two. Let them run `falling-specials`.
- **Walking every floor.** It gives the right answer but depends on the height of the building. Let them run `huge-top-run`.

## Prerequisites

- Sorting a list of numbers.
- One pass over a list that remembers the previous item.
- A set, for the first approach.
