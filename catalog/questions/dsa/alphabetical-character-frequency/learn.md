## Pattern

Count with a hash map in one pass, then sort only the different characters.

## Key insight

Counting needs no order, and the answer lists each character once. So count first, and sort the few different characters instead of the whole string.

## Questions that lead there

1. Show `question`. Which of these boxes are never counted? Which characters come up more than once?
2. Should `T` come before or after `a` in the answer? What decides that?
3. Suppose the whole string were sorted by character code. Where would all the small o's be? Show `runs`, then step through it.
4. The sort put every repeated character in order. How many times does the answer list each one?
5. To count the o's, does it matter where they stand in the string?
6. So what could you keep while reading the string once? Show `counting`, then step through it. Stop at the second capital T and ask what changes.
7. What is still wrong with the counts after the last box?
8. How many things are left to sort? Show `listing`, then step through it.
9. The string can hold 100,000 characters. How many different ones can it have, at most?
10. What would change if the characters were sorted as a dictionary sorts words? Show `ignoring-case`, then step through it.

## Traps

- **Sorting as a dictionary would.** Put up the picture of sorting as if case didn't matter. Ask which code is lower, the one for capital Z or for small y. Let them run `mixed-case-trap`.
- **Counting capitals and small letters together.** Ask what the answer for "AaAa" should be. Let them run `case-pair`.
- **Counting the spaces.** Ask which character would come first in the answer. Let them run `padded-single`.
- **Listing in the order met.** The counts are right but the list isn't. Let them run `descending`.
- **Counting only letters.** Digits and punctuation count too. Let them run `punctuation`.

## Prerequisites

- Reading a string one character at a time.
- Looking up and changing a value in a hash map.
- Knowing that each character has a code, and that characters are compared by it.
