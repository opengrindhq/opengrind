## Pattern

A small class design: group records by a key and keep each group in the order its records arrived.

## Key insight

Events never touch each other, so each event needs only its own list of listeners in the order added. Every add is a new entry with a mark saying whether it is a once listener. emit reads the list front to back, then keeps only the entries not marked once, built as a new list in one pass.

## Questions that lead there

1. If you kept every listener of every event in one big list, what would emit have to step over?
2. Does a call on one event ever need to look at another event's listeners?
3. The same id can be added to one event three times. What must your structure hold after that?
4. emit must report listeners in the order they were added. Which plain structure keeps that order for free?
5. After emit, the once listeners must go. What goes wrong if you delete them one by one while walking the list by position?
6. How could you end up with the listeners to keep without deleting anything in place?

## Traps

- **Keying listeners by id.** A set or a map keyed by id holds each id once, so repeated adds vanish. Ask: after adding id five three times, how many entries do you hold? Run `same-id-three-times`.
- **Deleting while walking.** Removing an entry shifts the next one into the slot the loop just checked, so it is skipped. Ask: after deleting at a position, what sits at that position now? Run `adjacent-once`.
- **off removes every copy.** A filter on the id drops all matches, but off removes only the earliest one. Ask: with the same id added twice and one off, how many should be left? Run `off-one-of-two`.
- **Once listeners never removed.** Forgetting to drop them after emit makes them run again. Ask: what does a second emit return? Run `single-once`.

## Prerequisites

- A hash map from a string to a list in your language.
- Appending to a list, removing at a position, and building a filtered copy.
- Writing a class with methods that share state.
