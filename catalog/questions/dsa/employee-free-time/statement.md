Several workers each have a list of busy blocks. A block is a start time and an end time. Each worker's blocks are given as one flat list, `[start, end, start, end, ...]`, listed in order of start time. The blocks of one worker never overlap, though two of them may touch.

A moment is free for everyone when no worker is busy at that moment.

Return every stretch of time that is free for everyone and lies between two busy blocks. Give each stretch as a `[start, end]` pair, in order from the earliest. Time before the first busy block and after the last one is not returned. A stretch must have positive length, so blocks that touch leave no gap.

## Constraints

- `1 <= schedule.length <= 50`
- `0 <= schedule[i].length <= 100`, and every length is even
- `0 <= start < end <= 10^8` for every block
- The blocks of one worker are listed in order of start time and do not overlap
