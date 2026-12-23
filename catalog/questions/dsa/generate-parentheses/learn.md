## Pattern

Backtracking: build each answer one character at a time, and refuse a character that could never lead to an answer.

## Key insight

Two counts are enough. A `(` is allowed while fewer than `n` are used. A `)` is allowed while fewer `)` than `(` are used. Every string built under those rules can be finished, so no work is wasted.

## Questions that lead there

1. Show `question`. What makes a string well-formed? Is `)(` one?
2. How would you find them all with no cleverness? How many strings of `2n` characters are there?
3. How do you test one string by reading it once? Show `every-string`, then step through it.
4. In what two ways did a string fail?
5. When did we first know that `)(((` was lost? How much more did we write after that?
6. Building one character at a time, when is a `(` allowed? When is a `)` allowed? Show `two-counts`, then step through it.
7. Pick a crossed-out box. Which rule refused it, and what would have grown under it?
8. Can a string that obeys both rules ever get stuck before it is full?
9. So what does the running time depend on?

## Traps

- **A closing with no opening waiting.** Allowing a `)` while any are spare lets a string start with one. Ask what the two counts must say before a `)` is safe. Let them run `two-pairs`.
- **Repeats from inserting pairs.** Ask whether two insert positions can give the same string. Let them run `two-pairs`.
- **Wrapping a smaller answer, or adding one pair beside it.** Ask how `(())(())` could be made that way. Let them run `four-pairs`.
- **Forgetting to take a character back.** This only bites when all calls share one buffer. Ask what the buffer holds when the first choice returns. Let them run `two-pairs`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- Building a string one character at a time.
