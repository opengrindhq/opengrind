## Pattern

Filter a list: walk it once, test each item on its own, and add the ones that pass to a new list.

## Key insight

Whether a record is kept depends only on that record. So nothing has to be deleted or moved: each match is added to the end of the answer, and the order stays right.

## Questions that lead there

1. Show `question`. Which part of a record decides whether it is kept?
2. How do you get that part out of one line of text?
3. Look at the six records. Which ones match, and which ones only come close?
4. Suppose you delete every record that does not match. What happens to the lines below a deleted one? Show `delete-lines`, then step through it.
5. After a delete, which row do you look at next, and why?
6. With 100,000 records and no match, about how many moves is that?
7. Does keeping one record ever depend on another record? So what could you do instead of deleting? Show `walk`, then step through it.
8. Why is the answer already in the right order at the end?
9. What should come back when nothing matched, and when can you be sure? Show `none-kept`, then step through it.

## Traps

- **Searching for the word.** Looking for `Foundry` anywhere in the line also accepts `Foundry Shop`. Let them run `near-name-trap`.
- **Ignoring case.** Lowercasing the branch also accepts one written with a small f or all in capitals. Let them run `case-trap`.
- **Trimming the branch.** The task says a space after the branch makes it a different one. Let them run `trailing-space`.
- **Forgetting the message.** An empty answer must become the one fixed line. Let them run `empty-list`.
- **Stepping on after a delete.** In the deleting version, the next record has moved into the same row. Ask who checks it, then let them run `case-trap`.

## Prerequisites

- Looping over a list and adding to the end of another.
- Cutting a line of text at its commas.
