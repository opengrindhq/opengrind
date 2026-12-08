## Pattern

A mapping built in one pass over a key, then applied to every letter of a message.

## Key insight

The first appearance of each letter in the key sets its place. Later appearances change nothing, and spaces take no place.

## Questions that lead there

1. Which letters of the key matter for the order of the alphabet?
2. What happens to a letter that shows up a second time in the key?
3. Which way does your mapping point: from the key letter to the plain letter, or back?
4. How many letters can the mapping hold at most?
5. Once the mapping is built, what is left to do with the message?

## Traps

- **Pointing the mapping the wrong way.** Ask which letter the message's first letter should become. Let them run `direction-trap`.
- **Letting a later appearance win.** Ask what a repeated letter should do to its place. Let them run `last-seen-trap`.

## Prerequisites

- Strings and one pass over them.
- Mapping one character to another with a dictionary or an array.
