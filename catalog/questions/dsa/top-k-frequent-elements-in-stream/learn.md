## Pattern

Counting with a hash map, plus a short sorted list in which only the number that just arrived is placed again.

## Key insight

One arrival changes one count. All the other numbers keep their order, so take the new number out, put it back in its right place, and cut the list to `k`.

## Questions that lead there

1. Show `question`. Why does the report stay the same when the 3 arrives?
2. How would you make one report with no cleverness at all?
3. How much of that work is repeated for the next report? Show `recount`, then step through it.
4. About how many numbers does that read for a stream of 100,000?
5. When one number arrives, whose count changes? What does that say about the order of all the others?
6. So what would you keep from one report to the next? Show `move` at its start.
7. Where does the new number go, and how do you find its place? Step through `move`, asking for the place before each step.
8. At the step where the 7 is pushed off the list: how could it ever get back? What must we remember for that?
9. What if the number that arrives is already on the list? Show `stuck` and ask what went wrong.
10. How much work is one arrival now?

## Traps

- **Leaving a listed number where it is.** Its count rose, so it may pass the number ahead. Let them run `tie-trap`: the last report should be `[4, 3]`.
- **Placing a listed number without taking it out first.** It then sits on the list twice. Let them run `example-1`, where the second 1 makes `[1, 1]`.
- **Forgetting the count of a number that falls off the list.** Let them run `example-4`. When the 9 comes back, it starts from 1 again and misses first place.
- **Leaving a tie in order of arrival.** Ask who goes first when two counts are equal. Let them run `falling-pair`: the second report should be `[8, 9]`.
- **Saving the list itself, not a copy.** Every report then shows the final list. Let them run `example-1`.

## Prerequisites

- A hash map from a value to its count.
- Putting an item into a sorted list at the right place.
- Sorting by two rules: count first, then value.
