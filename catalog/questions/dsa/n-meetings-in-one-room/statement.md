You have one meeting room and a list of meetings. Meeting `i` runs from `starts[i]` to `ends[i]`.

The room can hold only one meeting at a time. A meeting that starts at the exact moment another one ends overlaps with it, so the two can't both use the room.

<figure data-figure="question"></figure>

Return the largest number of meetings the room can hold.

The meetings can be in any order. Two meetings can have the same start and end; they count as separate meetings, and they overlap.

## Constraints

- `1 <= starts.length <= 10^5`
- `starts.length` equals `ends.length`
- `0 <= starts[i] < ends[i] <= 10^5`
