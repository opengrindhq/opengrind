## Pattern

Frequency counting, then grouping: keep one count for each name in a hash map, then turn the map around so each count holds its names.

## Key insight

A name's running count already covers every earlier copy of it, so one pass gives every count. Filing each name under its count then gives the groups.

## Questions that lead there

1. Show `question`. Why does `mug` come after `bowl` and `tray`?
2. With nothing stored, how would you count one name? And then all of them?
3. Show `scan-each`, then step through it. What did the grey cells tell us?
4. How many looks is that for 100,000 names that are all different?
5. While reading for `sofa` we passed every `lamp`. What could we have kept?
6. Show `count-once`, then step through it. When the second `sofa` arrives, how do we know its new count without reading back?
7. Now we can go from a name to its count. What does the answer need us to go from, and to?
8. Show `file-by-count`, then step through it. Which names end up on the same line, and why?
9. Look at the finished lines. What two things are still in the wrong order?
10. Show `put-in-order`, then step through it. Why does the group built last go first?

## Traps

- **Returning the groups in the order they were built.** Ask: "Which count was met first here, and is it the smallest?" Let them run `mixed-counts`.
- **Leaving the names in a group unsorted.** Ask: "In what order did these names go into the group?" Let them run `unsorted-trio`.
- **Making the names lower case before counting.** Ask: "Are Pen and pen the same name here?" Let them run `case-sensitive`.
- **Ignoring case when sorting.** Ask: "Which has the smaller character code, a capital E or a small e?" Let them run `case-sensitive`.

## Prerequisites

- Hash maps: storing a value under a key and finding it again.
- Sorting a list of strings and a list of numbers.
