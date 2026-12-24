Several workers each have a list of busy blocks. A block has a start time and an end time. Each worker's blocks come as one flat list, `[start, end, start, end, ...]`, in order of start time.

The blocks of one worker never overlap, though one may start exactly when another ends. Blocks of different workers may overlap. A worker with an empty list is never busy.

Return every stretch of time when no worker is busy and that lies between two busy blocks. Give each stretch as a `[start, end]` pair, as long as it can be, in order from the earliest.

- Time before the first busy block, or after all of them have ended, is not returned.
- A stretch must have positive length, so blocks that touch leave nothing between them.
- If there is no such stretch, return an empty list.

The picture below draws the first example, with a row for each worker.

<figure data-figure="question"></figure>

## Constraints

- `1 <= schedule.length <= 50`
- `0 <= schedule[i].length <= 100`, and every length is even
- `0 <= start < end <= 10^8` for every block
- The blocks of one worker are listed in order of start time and do not overlap
