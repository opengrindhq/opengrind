## Pattern

A list and one position in it that goes round: the place of the server due next, moved by one on each call and back to 0 after the last place.

## Key insight

The position stands for a server, not a number. A removal moves every later server one place left. If the server that is due was one of them, the position moves back with it.

## Questions that lead there

1. Show `question`. Which server does each `next()` return, and who is due after `b` is removed?
2. Forget `add` and `remove` for now. What is the least you must remember between two calls to `next()`?
3. The last server in the list has just had its turn. Where does the position go, and which sum takes it there?
4. A server joins at the end of the list. Does the position have to change?
5. Now a server is taken out. What happens to the places of the servers behind it?
6. Show `skipped-server`, then step to the removal. Who was due before it, and who does `pos` point at now?
7. So what should `pos` do when the removed server was before it? What if it was after it?
8. What if the removed server was the one that was due? Who slides into its place?
9. And if that server was also the last in the list?
10. Show `turns`, then step through it. Before each step, ask where `pos` will be.

## Traps

- **Leaving the position alone.** After a removal before it, the old number points one server too far, and the server that was due is skipped. Let them run `remove-served`.
- **Moving back when the server due next is removed.** Writing `i <= pos` sends the turn back to a server that has just had it. Let them run `remove-due`.
- **No wrap after a removal.** When the last server was due and leaves, the position is past the end of the list. Let them run `wrap-after-remove`.
- **Wrapping late.** If the position goes back to 0 only at the start of the following `next()`, a server added in between takes the turn too soon. Let them run `grow-from-one`.
- **Turning a queue instead.** Moving each server from the front to the back loses the end of the list, so a server that joins in the middle of a round gets the wrong turn. Let them run `example-3`.

## Prerequisites

- Lists: adding at the end, and what removing from the middle does to the places after it.
- The remainder operation, `%`.
