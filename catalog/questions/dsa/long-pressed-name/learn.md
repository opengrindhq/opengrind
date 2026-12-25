## Pattern

Two pointers that move forward through two strings, where every letter of one must be explained by the other.

## Key insight

A typed letter has only two possible reasons. It is the next letter of the name, or it repeats the letter just before it. When both fit, count it for the name: any equal letters that follow can still be held.

## Questions that lead there

1. Show `question`. Which typed letters came from each key press?
2. Take one letter in the typed text. What are the only two reasons it can be there?
3. How could you try both reasons everywhere, without missing a split? Show `cells`, then step through it.
4. In that table, what does a green neighbour mean? What does a blue one mean?
5. For two strings of 1,000 letters, how many cells is that? Do we need them all?
6. Now read the typed text once. What do you have to remember about the name? Show `walk`, then step through it.
7. At the second e, both reasons fit. Which one do you pick, and what could go wrong with the other?
8. What if neither reason fits? Show `stray`, then step through it.
9. The typed text has ended and every letter had a reason. Are we done? Show `unfinished`, then step through it.

## Traps

- **Comparing letter counts only.** Ask: "Does the order of the letters on screen matter?" Let them run `same-letters-other-order`.
- **Allowing extra letters anywhere.** Ask: "The name is finished. Which letters may still come out?" Let them run `trailing-letter`.
- **Forgetting to check that the name is finished.** Ask: "How many typed letters do four equal name letters need?" Let them run `shorter-same-letter`.
- **Calling a letter held whenever it repeats, before checking the name.** Ask: "What happens to the second letter of a double?" Let them run `example-4`.
- **Treating the first typed letter as a repeat.** Ask: "Can the very first letter repeat anything?" Let them run `wrong-first-letter`.

## Prerequisites

- Reading a string with an index.
- Walking two strings with one index in each.
