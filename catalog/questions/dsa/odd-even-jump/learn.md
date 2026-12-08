## Pattern

Two kinds of step alternate, so each index has two states that depend on the states to its right. Fill them in from right to left.

## Key insight

Each index has one odd destination and one even destination. Once those are known, the question for an index is about two later indices, not about every walk from the start.

## Questions that lead there

1. Start from the last index. Which indices reach it in one jump?
2. Does the walk from an index depend on how it arrived there? Which facts about an index do you need?
3. For the odd jump from one index, which later values can it take, and which one wins?
4. For the even jump, what changes? Which value wins now?
5. If two later indices hold the same value, which one does the rule pick?
6. Once every index knows its two destinations, how would you fill in the answers?

## Traps

- **Taking the nearest index that passes.** Ask: "Is the first later index that is big enough always the best one?" Let them run `nearest-not-smallest`.
- **Forgetting the even jump.** Ask what happens after the first jump. Let them run `needs-even-jump`.
- **Picking the later of two equal values.** Ask which index the rule says to take. Let them run `tie-for-odd-jump`.
- **Assuming most starts are good.** Ask what a start on a falling array can do. Let them run `falling-run`.

## Prerequisites

- Arrays and a single pass over them.
- Sorted lists, and finding the nearest value above or below one.
- Tables of true and false built one step at a time.
