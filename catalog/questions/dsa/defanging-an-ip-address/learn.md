## Pattern

Read a text once and build a new one, where each character alone decides what is written for it.

## Key insight

A dot becomes the bracketed dot and a digit stays the same. The character itself tells you which, so the numbers in the address never matter.

## Questions that lead there

1. Show `question`. Which characters change, and which stay the same?
2. What do you need to know about a character to decide what to write for it?
3. Does it help to know the value of a number, or how many digits it has?
4. So what would one loop over the address write at each character? Show `one-pass`, then step through it.
5. Stop at the first dot. What is written below it, and why?
6. At the last two dots, the number before is a single zero. Does anything change?
7. How do you know that no dot is missed and none is wrapped twice?
8. How long is the new text, compared with the address?
9. Which library call would do the same, and does it replace every dot or only the first?

## Traps

- **Skipping dots after a number with one digit.** Ask: "Does a number with one digit still need its dot wrapped?" Let them run `typical-address`.
- **Replacing only the first dot.** Some library calls stop after one match. Let them run `example-2` and count the wrapped dots.
- **A bare dot in a regular expression.** There it matches any character, so the digits are lost too. Let them run `single-digit-parts`.
- **Wrapping a dot, then searching again from the start.** Ask: "Is there still a dot in the text you just wrote?" On `zero-address` the search never ends.

## Prerequisites

- Reading a string one character at a time.
- Building a new string from pieces.
