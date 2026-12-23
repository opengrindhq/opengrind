## Pattern

A list for random picks and a hash map for finding values, changed together on every call. Removing from the list is a swap and pop: the last copy fills the gap.

## Key insight

The order of the list means nothing, so the last copy can fill any gap in one move. A value can have several copies, so the map keeps a set of positions for each value, not one position. When a copy moves, its value's set must change too.

## Questions that lead there

1. Show `question`. After the first four inserts, how many copies are held? Which value should `get_random` return most often?
2. What is the plainest way to store the copies so that a random pick is fair? Show `scan`, then step through it.
3. In that list, how many copies can one `insert` or `remove` read? What if 30,000 copies are held?
4. Which two jobs make `remove` slow in the list? One is finding the copy. What is the other?
5. What finds a value in one step? What should it keep for a value that has two copies?
6. Does the order of the list matter to any of the three methods? So what could fill the gap instead of shifting everything?
7. Show `fill-gap`, then step through it. At `remove(5)`, which copy moves, and which set must change?
8. The next call is `remove(3)`. Where would it look if that set had not changed?
9. At `remove(8)`, why does nothing move?
10. What does each call cost now, and what do the sets add to the space?

## Traps

- **One remove takes out every copy.** Ask how many copies are left after one of two is removed. Let them run `twice-then-remove`.
- **Drawing from the distinct values.** Ask how often a value with three copies should come up beside a value with one. Let them run `skewed-draws`.
- **The moved copy's set left as it was.** Ask where the map thinks the moved copy is. Let them run `moved-copy-removed-next`.
- **Filling a gap that isn't there.** Ask what should happen when the copy taken out is the last in the list. Its position must not go back into a set.
- **Searching the list on every call.** Let them run `scan-killer`.

## Prerequisites

- Hash maps and sets: finding, adding and removing in one step on average.
- Lists: reading a position, and adding or dropping the last item, in one step.
- Drawing a random position in a list.
