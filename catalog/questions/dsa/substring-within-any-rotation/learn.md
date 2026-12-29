## Pattern

Write a string twice, end to end, and every rotation of it stands inside the result as a substring.

## Key insight

The rotation that begins at letter k reads s from k to its end, then carries on from the start. In `s + s`, the second copy already puts those first letters there. So a piece of a rotation is a piece of `s + s`, and one search for `t` covers them all. This needs `t` to be no longer than `s`.

## Questions that lead there

1. Show `question`. What does a rotation do to s? Do two by hand.
2. How many different places can a rotation begin, for a string of n letters?
3. If t sits in the middle of one rotation, is there another rotation that begins with t?
4. How would you build the rotation that begins at letter k from two pieces of s? Show `every-rotation`, then step through it.
5. What does that cost for a string of 100,000 letters, and which part of the work is repeated?
6. The moved letters go after the end of s. What could you write after s so that they are already there?
7. Show `rotations-inside` and take two steps. Where do the orange letters stand in the top row?
8. How do you check every rotation at once now? Show `t-inside`, then step through it.
9. What does a failed search tell you? Show `no-match`.
10. Is every match in the top row inside a rotation? Try s as abc and t as cabc, then show `length-check`.

## Traps

- **Searching s alone.** Ask: "In a rotation, what can come right after the last letter of s?" Let them run `wrap-around`.
- **Skipping the length check.** Ask: "How many letters does any rotation of s have?" Let them run `longer-than-s`, then `one-past-end`.
- **Missing the last rotation.** Ask: "Which rotation begins with the last letter of s?" Let them run `example-1`.
- **Checking only that s has the letters of t.** Ask whether the letters must be side by side. Let them run `not-circular`.

## Prerequisites

- Cutting a string into pieces and joining strings.
- Substring search: finding one string inside another.
