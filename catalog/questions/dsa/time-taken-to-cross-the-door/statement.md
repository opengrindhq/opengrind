A single doorway can carry one person per second. Persons are labelled from 0 in list order. Person `i` becomes ready at second `arrival[i]`. `state[i]` is 0 when that person is heading inward and 1 when heading outward.

A crossing takes one second, and only people who are already ready may cross. Before second 0 the doorway has not been used by anyone.

In each second where at least one person is ready and has not yet crossed, pick the one person who crosses (if nobody is waiting, the doorway stays unused that second):
- If the doorway was used during the previous second, prefer people heading the same way it was just used. Pick from them if any are waiting.
- Otherwise, prefer people heading outward.
- If nobody waiting fits the preferred direction, pick from the people heading the other way.
- Within the chosen direction, the lower label goes first.

Return a list whose entry `i` is the second when person `i` gets through.

## Constraints

- `1 <= arrival.length == state.length <= 10^5`
- `0 <= arrival[i] <= 10^9`
- `arrival` is sorted in non-decreasing order
- `state[i]` is 0 or 1
