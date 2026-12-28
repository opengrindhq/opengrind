People want to pass through one door, some going in and some going out. Only one person can cross in each second.

People are numbered from 0, in list order. Person `i` is ready at second `arrival[i]`. They are going in when `state[i]` is 0, and out when it is 1.

<figure data-figure="question"></figure>

Only people who are ready and have not crossed yet are waiting. A person may cross in the same second they become ready. If nobody is waiting, the door stays unused that second. Otherwise exactly one person crosses, chosen like this:

- If the door was used in the second just before, people going the same way as that crossing are preferred.
- If it was not, people going out are preferred. This is also the case at second 0.
- If nobody waiting is going the preferred way, someone going the other way crosses.
- Among people going the chosen way, the lowest number goes first.

Return a list whose entry `i` is the second in which person `i` crosses.

## Constraints

- `1 <= arrival.length == state.length <= 10^5`
- `0 <= arrival[i] <= 10^9`
- `arrival` is sorted in non-decreasing order, so several people may be ready at the same second
- `state[i]` is 0 or 1
