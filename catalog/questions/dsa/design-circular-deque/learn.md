## Pattern

A fixed set of places reused in a loop, with a moving start index. Design questions like this ask you to keep every operation cheap without moving the stored items.

## Key insight

Adding or removing at one end only changes that end's index and the count. Nothing else needs to move, so room freed at one end can be reused by the other end.

## Questions that lead there

- What happens to the other items when you add at the front of a list?
- If the front is always at one place, where does an index go when it runs past the last place?
- Which places hold real items right now, and how do you tell the free ones apart?

## Traps

- Reading the rear as the place after the last item, or past the end, after the front has moved: `rear-across-wrap`.
- Adding at the front of a full deque and still reporting success: `insert-when-full`.
- Returning a stale value from an empty deque instead of -1: `rear-after-emptying`.

## Prerequisites

- Index arithmetic and wrapping with modulo
- Basic class design and methods that return a status
