## Pattern

Keep a sorted history of changes for each element, and binary search it by save number.

## Key insight

An element's value only changes in a `set`, so store the sets and copy nothing. A save shows the newest entry written at or before it. Entries are added in order, so binary search finds that one.

## Questions that lead there

1. Show `question`. Why does the read of element 2 at save 0 return 7, when element 2 is 9 by then?
2. What is the simplest thing `snap` could do? What does it cost with 50,000 elements and 25,000 saves?
3. When can one element's value change? So what is worth writing down?
4. Show `changes`, then step through it. What does `snap` do to the rows?
5. A `set` comes twice before the same save. Can any read ask for the first value?
6. Two saves are taken in a row. Which entry does the second one show?
7. Say the rule for a read in one sentence. Then show `scan` and step through it.
8. One element is set after every save, 12,500 times, and the reads ask for old saves. How much work is each read?
9. Look at the save numbers along one row. What order are they in, and why?
10. If the middle entry is too late, what else is too late? Show `halve`, then step through it.
11. If the middle entry is not too late, why can the entries before it go?

## Traps

- **Keeping only the latest value.** Ask: "What should a read return for a save taken before the last set?" Let them run `trap-old-value-after-set`.
- **Reading the first change at or after the save.** Ask which value a save shows when it falls between two changes. Let them run `trap-between-snaps`.
- **Looking for an entry with exactly that save number.** Ask what happens when nothing was set for it. Let them run `many-snaps-same`.
- **Several sets before one save.** Ask what the save should show. Let them run `repeat-same-snap`.
- **Reading an element that was never set.** Ask what its row holds. Let them run `min-length-no-snap`.
- **A search that never ends.** Two entries are left and the middle rounds down to the first of them. Ask what changes on the next pass. Let them run `trap-old-value-after-set`.

## Prerequisites

- Lists of pairs.
- Binary search on a sorted list, including the last item at or below a value.
