## Pattern

Binary search for an edge, not for a value. In a sorted list, a yes-or-no question whose answer changes once can be settled by halving.

## Key insight

All copies of the target form one block. Ask "is this value at least the target?" and the answers change from no to yes once, at the first copy. Ask "is it above the target?" and they change once, just after the last copy. Two searches find the two changes.

## Questions that lead there

1. Show `question`. Which two positions do we want?
2. What would you do with no cleverness at all? Show `scan`, then step through it. How many looks is that for 100,000 values?
3. An ordinary binary search looks at the middle first. Here that is position 3, a 4. Is it the first copy, the last, or neither? How could you tell?
4. What if you walk outwards from that copy, and every value is a 4?
5. Show `edges` with the list only. Say each value is "below 4" or "at least 4". How many times does the answer change along the list?
6. Now show where the block starts. Which question would mark the other end? Then show where the block ends.
7. You look at the middle and it is blue. What do you know about everything after it? Could an earlier cell be blue?
8. Show `halve`, then step through it. When do you know the search is over?
9. How can the same function do the second search?
10. What does the first search return when the target isn't there? Show `missing`, which skips the check, then step through it. What should the code have asked?

## Traps

- **Stopping at the first match.** Ask: "You found one 3. How do you know there isn't another beside it?" Let them run `copies-in-middle`.
- **Forgetting the missing case.** Ask what the first search returns when there is nothing to find. Let them run `gap-between-values`.
- **Reading past the end.** Ask where the first search ends when every value is too low. Let them run `above-range`, then `empty-list`.
- **Off by one at the end.** Ask what the second search returns when the block runs to the end of the list. Let them run `end-of-list`.

## Prerequisites

- Sorted lists, and what the order promises.
- Ordinary binary search: look at the middle and drop a half.
