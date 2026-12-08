## Pattern

Lazy traversal of a tree-shaped structure, where the traversal pauses between calls and must remember its place.

## Key insight

Nested lists form a tree, and a depth-first walk over it visits the numbers in the required order. An iterator cannot pause inside a recursive call, so it keeps the path it is on as an explicit stack, one frame per list it has entered, each with a position.

## Questions that lead there

1. If the caller stops after the first call, how much of the list did you need to read?
2. What is the state of the walk between two calls, and where could you keep it?
3. When a list runs out, which list is the walk back in?
4. When has_next is asked, what must it do before it can answer true?
5. What is the most memory the iterator needs at once, and how does that depend on the nesting?

## Traps

- **Stopping at an empty list.** Ask what has_next should say when the next thing is an empty list. Let them run `trap-empty-middle`, and `trailing-empties` for empty lists after the last number.
- **Moving on when has_next is asked.** Ask what happens if has_next is called twice in a row. Let them run `repeat-has-next`.
- **Flattening only one level.** Ask how deep the walk has to go. Let them run `trap-two-deep`.

## Prerequisites

- Recursion and depth-first traversal of a tree.
- Stacks, and why a stack can replace recursion.
