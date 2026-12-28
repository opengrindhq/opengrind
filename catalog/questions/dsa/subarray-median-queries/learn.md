## Pattern

Search among the values instead of the positions, with counts kept for every prefix. The tree that keeps them all is a persistent segment tree.

## Key insight

The median's half is decided by one count: how many of the part's values lie in the lower half. That count is the prefix at the part's end minus the prefix just before its start.

## Questions that lead there

1. Show `question`. For five values, which place is the median? And for four?
2. What is the simplest way to answer one query? Show `sort-again`, then step through it.
3. What does that cost for 100,000 long parts? What is thrown away after each one?
4. Say a part has five values and three of them are 20 or less. Is the median above 20?
5. So what one number would let you rule out half of the values?
6. You know how many of the first 6 values are 20 or less. What else tells you the number for positions 2 to 6?
7. Which ranges of values will the halving ask about? Show `prefix-counts`, then step through it. How many boxes are new in each row?
8. How can a new row use the old boxes without copying them? Show `share` one stage at a time.
9. Now answer a query with two rows. Show `walk`, then step through it. What happens to the place we want when we go to the upper half?
10. How many counts does one query take for 100,000 different values?

## Traps

- **Taking half the length, rounded down.** For three values that gives place 1, not 2. Let them run `odd-length-trap`.
- **Taking the upper middle of an even length.** Four values use place 2, not 3. Let them run `even-lengths`.
- **Starting from the row at the part's first position.** That row already counts the first value, so it gets subtracted. Let them run `increasing`.
- **Keeping the same place after going to the upper half.** The values skipped below it must come off. Let them run `mixed-signs`.
- **Changing the old boxes when adding a value.** Then earlier rows count values that come later. Let them run `example-2`.

## Prerequisites

- Prefix sums: a range's total as one prefix minus another.
- Binary search.
- Binary trees and a simple recursive function on them.
