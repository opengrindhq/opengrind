## Pattern

A stack of open groups: read the expression once, and finish each group when its closing bracket arrives.

## Key insight

The newest open group is always the next to close. When it does, its result is just one more value for the group around it, the same as a letter.

## Questions that lead there

1. Show `question`. Which group can you work out first, and why that one?
2. What would you write in place of a group once you know its value? Show `innermost`, then step through it.
3. How many passes does that take when 6,666 groups sit inside each other? What is read again each time?
4. Say you read left to right, once. When a closing bracket arrives, what do you need to know about its group?
5. Several groups are open. Which one does the next closing bracket finish?
6. What structure gives you the newest one first?
7. The group is finished. Who needs its result? Show `open-groups`, then step through it.
8. What changes with a third group inside, or with a NOT? Show `closings`, then step through it.
9. What if the whole expression is one letter?

## Traps

- **Treating AND like OR.** Ask what an AND needs before it is true. Let them run `and-trap`.
- **Splitting at every comma.** Ask which commas belong to the outer group. Let them run `nested-commas`.
- **Recursing on deep nesting.** Ask how many calls are open at once for 6,666 nested groups. Let them run `large-deep-nots`.
- **Expecting a group every time.** Ask which group a lone letter belongs to. Let them run `single-t`.

## Prerequisites

- Stacks: push, pop and reading the top.
- Boolean AND, OR and NOT, and how AND and OR combine a list of values.
