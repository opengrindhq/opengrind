## Pattern

Group entries by a key, and keep each group in the order its entries arrived.

## Key insight

A call on one event never needs another event's entries, so each event gets a list of its own. Every add is a new entry at the end, with a once mark. That keeps the list in the order `emit` must return. After an `emit`, build a new list from the entries not marked, and never delete from the list you are walking.

## Questions that lead there

1. Show `question`. What should each of the last four calls return?
2. What is the plainest thing to store that answers every call correctly? Show `one-list`, then step through it.
3. In that picture, what did the `off` for `load` have to read? What would it cost with 90,000 entries of other events?
4. Does a call on one event ever need another event's entries? What does that let you store instead?
5. Show `own-list`, then step through it. Why does a new entry go at the end?
6. The same id is added three times. How many entries must there be, and why isn't a set of ids enough?
7. Which entry does `off` remove, and why is the first match the right one? Show `off-one`, then step through it.
8. After an `emit`, the entries marked once must go. What could go wrong if you delete them during the walk? Show `skipped`, then step through it.
9. How can you get the list that is left without deleting anything during the walk?

## Traps

- **Storing each id once.** A set, or a map keyed by id, loses the repeated adds. Let them run `same-id-three-times`.
- **Deleting while walking.** Each delete moves the next entry into a position the walk has finished with. Let them run `adjacent-once`.
- **Removing every copy.** One call removes only the earliest match. Let them run `off-one-of-two`.
- **Never removing the once listeners.** They would run again on the next emit. Let them run `single-once`.
- **An event with no list.** Every call must still answer for it. Let them run `empty-unknown-event`.

## Prerequisites

- Looking up a value by its key in a hash map.
- Adding to the end of a list, removing at a position, and building a filtered copy.
- Writing a class whose methods share state.
