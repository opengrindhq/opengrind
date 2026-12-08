## Check every pair of slots

Take each slot of the first person with each slot of the second. The part they share runs from the later start to the earlier end. If that part is at least `duration` long, the meeting can start at the later start. Keep the earliest such start, or return an empty list if there is none.

This is correct and simple, but with 10,000 slots on each side it checks 100 million pairs: O(n * m) time, O(1) space.

## Sorted two pointers

Sort both lists by start. Keep one index into each list, and look at the two current slots. Their shared part is from the later start to the earlier end. If it is at least `duration` long, return it.

If it is too short, move past whichever current slot ends first. That slot cannot give a longer shared part with any later slot from the other list, because every later slot starts after it ends. So nothing is lost by dropping it.

On the first example, `slots1 = [[9, 12], [13, 20]]` and `slots2 = [[10, 11], [12, 18]]` with `duration = 2`:

| Slot 1 | Slot 2 | Shared part | Long enough | Move past |
|---|---|---|---|---|
| 9 to 12 | 10 to 11 | 10 to 11, 1 minute | no | the second slot (ends at 11) |
| 9 to 12 | 12 to 18 | 12 to 12, 0 minutes | no | the first slot (ends at 12) |
| 13 to 20 | 12 to 18 | 13 to 18, 5 minutes | yes | return 13 to 15 |

This takes O(n log n + m log m) time, for the sorting, and O(1) extra space.
