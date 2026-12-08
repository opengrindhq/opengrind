## Pattern

Walking a string once, where each character's position decides what the next one becomes.

## Key insight

Each digit depends only on the letter just before it, and that letter never changes. So one pass that reads the letter and writes the replacement for the digit after it is enough.

## Questions that lead there

1. Which characters are letters and which are digits, and is that pattern fixed?
2. For one digit, which other character decides what it becomes?
3. Does replacing one digit ever change the letter that a later digit depends on?
4. Given a letter and a digit, how would you write down the letter that many places after the first?
5. Could you handle all the digits in one walk through the string?

## Traps

- **Replacing every copy of a digit at once.** Ask: "If the same digit follows two different letters, can one replacement be right for both?" Let them run `same-digit-trap`.
- **The same bigger digit after two letters.** Ask: "Does a 4 after e give the same letter as a 4 after a?" Let them run `repeat-trap`.

## Prerequisites

- Strings and indexing by position.
- Turning a single character into a number, and back into a character.
