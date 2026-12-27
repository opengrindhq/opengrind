## Pattern

A sliding window over events in time order, with a hash map of counts for what is inside it, then one sort by count and name.

## Key insight

When one event arrives, most of the minute stays the same. Add one for the new event and take one off for each event that is now too old. Times never go down, so the old ones are always at the left end, and once out they never come back.

## Questions that lead there

1. Show `question`. The last event is at 80. Which events count, and what about the one at 20?
2. How would you find the counts for the last minute with no cleverness at all?
3. Another event arrives. How much of the minute really changed?
4. What does the new event do to the counts?
5. Which event could be too old now? Where is it in the list? Show `leave`, then step through it.
6. In the second step, why did `like` disappear from the counts while `buy` stayed?
7. When can you stop checking for old events, and why?
8. Could an event you dropped ever count again? Show `slide`, then step through it.
9. Pick any step. How do the counts compare with the dots in the green?
10. The counts are ready. What order do the names need? Show `rank`, then step through it.
11. `view` joined the counts before `like`, with the same count. Why is `view` left out?
12. There is a loop inside a loop. How many times can one event be dropped?

## Traps

- **Keeping an event exactly 60 seconds old.** Ask: "The last event is at 60. Is the one at 0 greater than 60 minus 60?" Let them run `minute-edge`.
- **Leaving a name at zero.** Ask: "Every event named a has left. What does your map still say about that name?" Let them run `far-apart`.
- **Dropping one event at most.** Ask: "How many events can one arrival push out?" Let them run `far-apart`.
- **Ties in the order the names joined.** Ask: "Two names have the same count. What decides which one your code puts first?" Let them run `example-4`.
- **Reversing the whole sort.** Ask: "The reverse puts high counts first. What does it do to the names in a tie?" Let them run `tie-alphabetical`.
- **Ignoring capitals.** Ask: "Which goes first in code point order, Zed or apple?" Let them run `uppercase-first`.

## Prerequisites

- Counting with a dictionary or map.
- Moving two positions along one list.
- Sorting by two rules at once.
