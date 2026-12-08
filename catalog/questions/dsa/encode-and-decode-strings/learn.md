## Pattern

Pack structured data into one string so the reader can find each piece again.

## Key insight

A separator fails as soon as the data can contain it. Put the size of each piece in front of it, and the reader knows where the piece ends without looking at its contents.

## Questions that lead there

1. What breaks if one of the strings contains the character you chose to split on?
2. What would the decoder need to know before reading each string?
3. How many characters does the decoder have to read for a string, and where can it get that number?
4. Does the number need to fit in one character? What if a string is eleven characters long?
5. How do you tell the number apart from the text that follows it?

## Traps

- **Separator inside the text.** A comma in a string splits it in two. Let them run `edge-separator-chars`.
- **Empty strings disappear.** Dropping empty pieces loses real strings. Let them run `edge-all-empty`.
- **Length in one digit.** Eleven characters need two digits. Let them run `edge-two-digit-lengths`.
- **Colon searched from the start.** Searching from the beginning finds the first colon in the text, not the one after the current length. Let them run `edge-digits-and-colons`.

## Prerequisites

- Reading and slicing strings by index.
- Converting between text and integers.
- Why a decoder can work from left to right with a current position.
