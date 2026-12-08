## Pattern

Many ranges on one line, where the job is to know what the ranges cover together.

## Key insight

Once the ranges are in order by start, a gap can only open when a range starts after everything kept so far has ended. And a range that sits inside a long one must never pull that end back.

## Questions that lead there

1. If you marked every moment someone is busy, what would you have to read afterwards? How long is the timeline?
2. Which block ends last among the ones seen so far? Does a later block ever change that?
3. Suppose one block sits entirely inside another. Which end should the kept block have?
4. When two blocks just touch, is there a moment that is free for everyone?
5. If the blocks were in order by start, how many would you need to look at to decide each gap?

## Traps

- **Pulling the end back.** Ask: "A short block sits inside a long one. What end should the kept block have?" Let them run `nested-block`.
- **Gaps between touching blocks.** Ask whether a zero-length stretch is free time. Let them run `touching-blocks`.

## Prerequisites

- Sorting pairs and walking through them once.
- Thinking about intervals as closed ranges with a start and an end.
