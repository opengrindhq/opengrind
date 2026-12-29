## Pattern

Greedy: put the items in value order, then take each one that the limits still allow.

## Key insight

The largest value still allowed is always safe to take. Any valid set without it has room for it, or holds a later item, no larger, that can make way.

## Questions that lead there

1. Show `question`. If there were no label rule, which items would you pick?
2. Which of those picks does the label rule forbid here?
3. Which one item would you pick first, and what does that pick use up?
4. How would you find the next one with no cleverness at all? Show `pick-best`, then step through it.
5. What happens to the other items of a label once it has given all it can?
6. How many looks is that when 20,000 items are wanted out of 20,000?
7. Do the values change between rounds? What could you do once, before the first pick?
8. Show `value-order`, then step through it. What two things are checked at each item?
9. The 7 is larger than the 6. Why is it right to skip the 7 and pick the 6?
10. Suppose somebody's set leaves out the largest allowed item. How would you put it in without lowering the total?

## Traps

- **Checking labels after cutting the list.** Ask: "You dropped the 8. Who takes its place?" Let them run `trap-label-limit`.
- **Letting a label give one too many.** Ask what the count is just before the item is picked. Let them run `one-label-many-items`.
- **Counting a skipped item as picked.** The walk then stops too early. Let them run `unsorted-mixed`.
- **Forgetting the total limit.** Let them run `wanted-binds`.

## Prerequisites

- Sorting a list of pairs by one of their fields.
- A hash map that keeps a count for each key.
