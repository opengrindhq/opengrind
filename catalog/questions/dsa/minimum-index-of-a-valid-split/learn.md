## Pattern

Count the whole list once, then move the cut and keep the number of copies of one value on the left.

## Key insight

A value that dominates both parts also dominates the whole list. The whole list has only one dominant value, so only that value can work. Each cut then needs its copies on the left. The copies on the right are the total minus those.

## Questions that lead there

1. Show `question`. Does 8 fill more than half of the left part? Of the right part?
2. How would you test every cut with no cleverness? Show `both-parts`, then step through it.
3. How many places does that read for a list of 100,000?
4. Say one value dominates both parts. In each part, does it have more copies than all the other values together?
5. Now join the parts. What does that say about the whole list? Show `same-value`, then step through it.
6. How many values can dominate the whole list? So which values are worth following?
7. The cut moves one place. Which copies change parts?
8. You know all the copies, and the copies on the left. How many are on the right? Show `moving-cut`, then step through it.
9. The left part passes. Can you stop? Show `no-valid-cut`, then step through it.
10. A value fills exactly half of a part. Is it dominant there? Show `half-or-more`, then step through it.

## Traps

- **Testing only the left part.** Ask: "The left part passes. What about the right part?" Let them run `left-side-only`.
- **Accepting exactly half.** Ask: "Four places, two copies. Is that more than half?" Let them run `exact-half-long`.
- **Using all the copies as the copies on the right.** Ask: "The left part already holds some. How many are left for the right part?" Let them run `huge-values`.

## Prerequisites

- Counting values with a hash map.
- Keeping a count while you walk through a list.
