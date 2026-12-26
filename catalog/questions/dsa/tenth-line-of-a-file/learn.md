## Pattern

Simple text parsing: find a line by counting the newlines in front of it.

## Key insight

Each newline ends exactly one line, so the tenth line begins just past the ninth newline. It ends at the next newline, or at the end of the text. Nothing after it matters, so stop reading there.

## Questions that lead there

1. Show `question`. Which text would you return, and what do you count to find it?
2. In the code, the file is one string. Which character tells you that a line has ended?
3. Suppose you split the text at each newline. Which index holds the tenth line? Show `pieces`, then step through it.
4. The split copies every line. Which of those copies do you need?
5. You know where one line begins. How do you find where the next one begins? Show `short-text`, then step through it.
6. What should the code do when a search finds no newline?
7. How many searches bring you to the start of the tenth line? Show `log`, then step through it.
8. Why are the last two rows never read, and what does that save?
9. How does the code find the end of the tenth line when no newline comes after it?

## Traps

- **Counting newlines instead of lines.** The candidate says there is no tenth line unless there are ten newlines. Ask: "Does the last line have to end in a newline?" Show the picture of a text with no final newline, then let them run `ten-lines-no-final-newline`.
- **Dropping empty lines.** Every later line then gets too low a number. Ask: "If line three is empty, is it still line three?" Show the picture of the dropped lines, then let them run `blank-lines-before-tenth`.
- **A split that knows too many line endings.** A built-in call that splits into lines may also split at a carriage return. Ask: "Which characters does your split treat as the end of a line?" Let them run `carriage-returns-kept`.
- **One index too far.** The candidate takes index 10, which holds line 11. Ask: "If the first line has index 0, where is the tenth?" Let them run `eleven-lines`.

## Prerequisites

- Strings, indexes and taking a part of a string.
- Searching a string for a character from a given position.
- Counting from zero and counting from one.
