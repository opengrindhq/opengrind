## Pattern

Simple text parsing: find a fixed line by counting the separators in front of it.

## Key insight

The tenth line starts right after the ninth newline and ends at the tenth newline or at the end of the text. Empty lines count like any other. So find nine newlines in turn, then cut out what follows, and stop there: nothing later in the file matters.

## Questions that lead there

1. Number the lines of the first example by hand. Which line is the tenth?
2. What marks the boundary between two lines?
3. If you split the text on newlines, which index holds the tenth line?
4. How many newlines does a file of exactly ten lines need? Does the last line have to end in one?
5. What happens to your count if line three is empty?
6. Your split reads the whole file. Once you have the tenth line, does anything after it change the answer?
7. How could you find the start and end of the tenth line without building every line?

## Traps

- **Counting newlines instead of lines.** The candidate returns nothing unless there are ten newlines. Ask: does the last line of a file always end in a newline? Run `ten-lines-no-final-newline`.
- **Dropping empty lines.** The candidate filters out blank lines before counting, which shifts every later line up. Ask: if line three is empty, is it still line three? Run `blank-lines-before-tenth`.
- **A split that knows too many line endings.** The candidate reaches for a built-in split-into-lines call, which also breaks at a carriage return. Ask: which characters does your split treat as the end of a line? Run `carriage-returns-kept`.
- **Off by one.** The candidate takes index ten after splitting and gets the eleventh line. Ask: if the first line is at index zero, where is the tenth? Run `eleven-lines`.

## Prerequisites

- Strings, indices and slicing.
- Searching a string for a character from a given start.
- Zero-based versus one-based counting.
