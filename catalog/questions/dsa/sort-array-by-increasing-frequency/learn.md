## Pattern

Count first, then sort by a key built from those counts.

## Key insight

Once you know how often each value appears, the whole problem is one sort. The count decides where a value goes, and the value itself breaks ties.

## Questions that lead there

1. If you knew how often each value appears, what would you sort by?
2. What happens to two values that appear equally often? Which one should come first?
3. Can one sort compare two numbers by two things at once?
4. How could you get a value's count without scanning the whole list again for every value?

## Traps

- **Ties in input order.** Ask what happens to 5, 7, 5, 9, 7, 9 when every value appears twice. Let them run `interleaved-ties`.
- **Ties smallest first.** Ask which value should come first when two counts match. Let them run `ties-by-value`.

## Prerequisites

- Sorting with a custom key.
- Counting occurrences with a dictionary or map.
