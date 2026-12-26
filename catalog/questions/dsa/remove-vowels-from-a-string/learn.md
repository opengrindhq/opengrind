## Pattern

One pass over a string that keeps some characters and skips the others, in order. This is called filtering.

## Key insight

Whether a character stays depends only on that character. So read the string once and add what you keep to the end of a new string. Nothing has to move, and the order comes out right by itself.

## Questions that lead there

1. Show `question`. Which characters have to go, and which stay?
2. Say you delete one vowel from the string. What happens to every character after it?
3. How many moves is that for a long string of vowels?
4. Does the choice for one character depend on any other character?
5. If you build the answer in a new string, where does each kept character go?
6. How do you tell whether a character is a vowel? What must the list hold? Show `one-pass`, then step through it.
7. Why are the kept characters still in the right order?
8. What is the answer when every character is a vowel? Show `nothing-left`, then step through it.
9. What goes wrong if the list holds only lowercase letters? Show `uppercase-kept`, then step through it.
10. And if you split the string into words first? Show `spaces-lost`, then step through it.

## Traps

- **Only lowercase vowels.** An uppercase vowel stays in. Ask: "Are uppercase O and lowercase o the same character to the code?" Let them run `mixed-case-trap`.
- **Losing the spaces.** Ask: "Is a space a vowel?" Let them run `vowel-spaces-trap`.
- **Counting y as a vowel.** Ask: "Which five letters does the statement name?" Let them run `y-not-vowel`.
- **Deleting while stepping forward.** The next character slides into the place just read and is never looked at. Ask: "After a deletion, what is at this position now?" Let them run `example-3`.

## Prerequisites

- Reading a string one character at a time.
- Building a string piece by piece, or a list that is joined at the end.
