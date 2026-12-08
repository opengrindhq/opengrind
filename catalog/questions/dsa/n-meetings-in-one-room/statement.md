You have one meeting room and a list of meetings. Meeting `i` runs from `starts[i]` to `ends[i]`. Only one meeting can use the room at a time. Return the largest number of meetings the room can hold. A meeting that starts at the exact moment another one ends counts as overlapping with it.

## Constraints

- `1 <= starts.length <= 10^5`
- `starts.length` equals `ends.length`
- `0 <= starts[i] < ends[i] <= 10^5`
