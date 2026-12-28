## Pattern

Keep the family as a tree, and walk it from the king only when the order is asked for: a person first, then each child's whole line. This is preorder, a depth-first search, with an explicit stack.

## Key insight

A death hides one name. It doesn't change who is whose child, so the tree stays as it is and the dead are only skipped when the order is listed. Their children are still reached through them.

## Questions that lead there

1. Show `question`. If bea were alive, who would come right after the king? Who would come after that?
2. Show `whole-line`. Where does the line of bea end, and who starts next?
3. Now bea dies. Which names in the row move? Which links in the family change?
4. What do we have to store for a birth, and what for a death? Show `records`, then step through it.
5. Why does adding a child to the end of the parent's list keep it in order of age?
6. What if a death took the person out of their parent's list? Show `cut-out`, then step through it.
7. The order is asked for at most 10 times. Is it better to keep it ready, or to work it out each time?
8. After listing a person, whose turn is it: someone who was already waiting, or that person's children? Which structure gives back the last thing you put in?
9. So which child goes on first? Show `walk`, then step through it. Watch cal and fay.
10. How many times is each person pushed and popped in one report?

## Traps

- **Cutting the dead out of the tree.** Ask how we would reach their children. Let them run `dead-middle`.
- **Skipping the children of the dead too.** The person is not listed, but their children still go on the stack. Let them run `skewed-line`.
- **Pushing the oldest child first.** Ask who is on top after the pushes. Let them run `eldest-first`.
- **Listing level by level.** Ask whether a grandchild comes before a younger child of the king. Let them run `eldest-first`.
- **Listing the king without a check.** The king can die too. Let them run `king-dies-with-heirs`.
- **Recursing without thinking about depth.** Ask how many calls are open at once if every person has only one child, for 100,000 people.

## Prerequisites

- Trees: parent, children, and everyone below a person.
- A hash map from a name to a list, and a set of names.
- Stacks: push, pop, and last in, first out.
