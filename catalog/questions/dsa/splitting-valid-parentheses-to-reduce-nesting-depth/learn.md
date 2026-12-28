## Pattern

One pass with a running depth, where each bracket's group comes from the level it sits on.

## Key insight

Pairs on the same level never sit inside each other. So a group is only as deep as the number of levels it holds, and sharing the levels in turn halves the depth.

## Questions that lead there

1. Show `question`. How deep is this string, and where?
2. How many ways are there to split eight brackets? And ten thousand?
3. At the deepest point three brackets are open. What is the least the deeper group can hold there?
4. Which adds depth: a pair beside another pair, or a pair inside one?
5. Pick any bracket. How many pairs are open around it? Show `levels`, then step through it.
6. Stop at the first closing bracket. Which row will it land on, and why that one?
7. What do the two brackets of a pair always have in common?
8. What if group A takes only the outer layer? Show `outer-only`, and step to the tallest column.
9. How could two groups share four levels fairly?
10. Show `alternate`, then step through it. Which colours are in the tallest column?
11. Why can no split do better than this one?

## Traps

- **Reading the depth before the change for both kinds of bracket.** The two brackets of a pair get different groups. Ask what each group reads for a single pair. Let them run `pair`.
- **Splitting off only the outer layer.** Ask how deep the rest still is. Let them run `four-deep-trap`.
- **Sending pairs to A and B in the order they open.** Two groups then take turns by order, not by nesting. Ask which pair the third one sits inside. Let them run `example-3`.
- **Leaving everything in one group.** Both groups are valid, but nothing is shared. Let them run `nested-pair`.

## Prerequisites

- What makes a string of brackets valid.
- Keeping a running count while reading a string.
- The remainder after dividing by 2.
