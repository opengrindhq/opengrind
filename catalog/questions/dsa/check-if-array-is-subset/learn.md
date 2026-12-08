## Pattern

Counting matches. Turn one list into counts, then spend those counts while walking the other list.

## Key insight

Each copy in `arr2` needs its own copy in `arr1`. One count per value records how many copies exist, so each element of `arr2` costs one lookup and one decrement instead of a full scan.

## Questions that lead there

1. If arr2 held just one value, how would you check it?
2. What goes wrong if arr2 repeats a value? Which of your checks would notice?
3. How many steps does scanning all of arr1 for each element take at 100,000 elements?
4. What information about arr1 would let you answer each element in one step?
5. Once a copy has been matched, what should happen to it?

## Traps

- **Only checking membership.** Ask what happens when a value is needed three times. Let them run `repeat-needed`.
- **Requiring equal counts.** Ask whether arr1 is allowed to hold values arr2 never uses. Let them run `equal-counts-extra`.
- **Forgetting to use up a copy.** Ask what stops one copy from serving every repeat. Let them run `all-equal-no`.

## Prerequisites

- Reading an array in one pass.
- Using a map from keys to counts.
