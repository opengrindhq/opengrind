## Pattern

A single pass over a list of events, where only one kind of event carries value.

## Key insight

A coin comes only from a booking. Freeing a room earns nothing, and the list is valid, so every plus query is a real booking. The answer is the number of plus queries, and no room state is needed.

## Questions that lead there

1. Which queries actually pay you?
2. How can you tell a paying query from the others in one look?
3. Does the history of a room change whether a later booking pays?
4. If not, what do you need to keep while you read the list?

## Traps

- **Counting every query.** Ask whether freeing a room pays anything. Let them run `nine-z-again`.
- **Counting distinct rooms.** Ask what happens when a room is booked for a second time. Let them run `same-room-cycles`.
- **Checking the wrong character.** Ask which character says whether a query is a booking. Let them run `one-floor-toggles`.

## Prerequisites

- Reading a list of strings and looking at a character of each one.
- Keeping a running counter in a single pass.
