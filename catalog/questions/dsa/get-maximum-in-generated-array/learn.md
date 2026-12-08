## Pattern

Fill a list where each entry depends on earlier entries, and track a running best as you go.

## Key insight

Each entry depends only on entries at about half its index. So the whole list can be filled in index order in one pass, and only the largest value needs to be remembered at the end.

## Questions that lead there

1. Work out the first six entries by hand. Which earlier entries does each one use?
2. For an odd index, which two entries does it add together?
3. Does any entry ever need a value that comes later in the list?
4. So in what order can you fill the list?
5. To answer, do you need every entry, or only the largest one so far?

## Traps

- **Doubling at odd indexes.** Ask which two entries the odd rule adds. Let them run `n-six-trap`.
- **Stopping one short.** Ask where the largest value sits for n = 11, and whether the loop reaches it. Let them run `n-eleven-last-max`.
- **Forgetting n = 0.** Ask how long the list is when n is 0, and whether index 1 exists. Let them run `n-zero`.

## Prerequisites

- Arrays and index arithmetic with halving.
- Keeping a running best.
