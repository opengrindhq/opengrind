## Pattern

A stack: the record changes and is read only at its newest end, in one pass over the entries.

## Key insight

A deleted score is never needed again, so take it off the record for good. Then the most recent scores are always at the end, where every entry reads, adds or removes.

## Questions that lead there

1. Show `question`. For each entry, which scores does it read, and which one does it add or remove?
2. Suppose a deleted score is only marked and stays in the list. What must the next double do to find its score?
3. What if there were 300 deletes in a row before it?
4. Does any later entry ever need a deleted score? So what can you do with it?
5. After a delete, which score is the most recent one? Where was it before?
6. So at which end does every entry work? What do you call a list used only at one end?
7. Show `record`, then step through it. Before each step, say what the top will be after it.
8. The entries are done. How do you get the answer from what is left?
9. Could you keep a running total as you go? What two things must a delete do then? Show `left-behind`, then step through it.
10. How many scores can the record hold at most?

## Traps

- **Reading a deleted score.** The code lowers its total on a delete but leaves the score in the list. Ask which score the next double should read. Let them run `cancel-then-double`.
- **Adding a deleted score.** The same slip, met by a plus. Ask which two scores are left to add. Let them run `sum-after-cancel`.
- **Forgetting the running total.** The score leaves the record but not the total. Ask what the total of an empty record is. Let them run `empty-at-end`.

## Prerequisites

- Lists, and reading their last one or two items.
- Turning text such as "-4" into an integer.
