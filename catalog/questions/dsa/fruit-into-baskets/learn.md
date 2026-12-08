## Pattern

A row of items, and the longest run of neighbours that stays within a limit on how many kinds it holds. The run can grow on the right and shrink on the left.

## Key insight

Keep one run at a time. Extend it to the right while it stays valid. When it breaks, shrink it from the left only until it is valid again. Each tree enters the run once and leaves it at most once, so the whole walk costs linear time. Remembering how many of each kind are in the run tells you when it has become invalid, and when a kind has left it.

## Questions that lead there

1. If the run from one tree breaks, do you need to start over from the next tree? What do you still know about the trees you kept?
2. When a third kind arrives, which trees must leave the run before it is valid again?
3. How would you know, without rereading the run, how many kinds it holds right now?
4. When a kind's count reaches zero, what should happen to that kind?
5. How many times does each tree enter the run, and how many times does it leave?

## Traps

- **Restarting the run.** A new run that begins at the tree that broke the old one loses the trees before it. Let them run `restart-trap`.
- **Keeping too little of the old run.** When a third kind arrives, the whole block of the kind just before it stays in the run, not one tree. Let them run `long-previous-block`.
- **Starting only from the first tree.** The best run may begin anywhere. Let them run `late-start`.
- **Keeping a kind with a zero count.** A kind that has left the run still counts as one, so the run shrinks too far. Let them run `best-inside`.

## Prerequisites

- Counting items with a map.
- Moving two indexes through a list.
- Taking a maximum as you go.
