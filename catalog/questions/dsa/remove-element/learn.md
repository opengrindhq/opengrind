## Pattern

Keeping the items that pass a test, when you can't change the list while you are still walking through it.

## Key insight

Choosing what to keep is simpler and safer than removing what to drop. Each item is looked at once, and nothing shifts under your feet.

## Questions that lead there

1. How many copies of the value does the answer have to leave out?
2. If you remove a number at this position, what moves into this position?
3. Which numbers do you need to look at, and in what order?
4. Where would you put a number that you keep?
5. What does the final answer look like when every number is removed?

## Traps

- **Removing only the first copy.** Ask how many copies of the value the answer must leave out. Let them run `repeated-value-trap`.
- **Skipping after a removal.** Ask which number moves into the position you just cleared. Let them run `adjacent-matches`.

## Prerequisites

- Lists and walking through them in order.
- Adding to a new list.
