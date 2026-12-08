## Pattern

Read the expression once and finish each group the moment its closing bracket appears.

## Key insight

Groups close in the reverse order they open. The most recent open group is always the next to finish, and its value feeds the group around it. A stack of open groups keeps that order with no rescanning.

## Questions that lead there

1. Read the expression from left to right. What do you know when you reach a closing bracket?
2. Which values belong to the group that just closed?
3. When that group closes, which group has to receive its value?
4. If several groups are open, which one closes first?
5. What structure keeps the open groups in that order?

## Traps

- **Treating AND like OR.** Ask what an AND needs before it is true. Let them run `and-trap`.
- **Splitting at every comma.** Ask which commas belong to the outer group. Let them run `nested-commas`.
- **Recursing on deep nesting.** Ask how many calls are open at once for 6,666 nested groups. Let them run `large-deep-nots`.

## Prerequisites

- Stacks: push, pop and reading the top.
- Boolean AND, OR and NOT, and how they combine a list of values.
