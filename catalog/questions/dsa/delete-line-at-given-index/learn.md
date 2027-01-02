## Pattern

Parsing a string: cut it into parts once, work on the list of parts, then put the string back together.

## Key insight

A string can't say where line k begins, but a list of its lines can: line k is item k. Newlines belong between lines, so the join puts back exactly as many as are needed.

## Questions that lead there

1. Show `question`. How many lines does this text have, and which of them are empty?
2. Which characters must go if we delete the line at `index`? What should the text look like afterwards?
3. Where in the string does line 3 begin? How could you find out with nothing but the characters?
4. Show `from-the-top`, then step through it. What do the orange characters cost us?
5. How much of that walking is done more than once? What would it be for 100,000 lines?
6. One walk already passes every newline. What could you write down on the way?
7. Show `cut-and-join`, then step through it. Once the lines are in a list, where is line `index`?
8. The list has no newlines in it. How many does the join put back, and where?
9. What if the text ends with a newline? Show `lost-last-line`, then step through it. What did this cut leave out?

## Traps

- **Losing the empty last line.** Python's splitlines adds no line after a final newline. Ask how many lines `a\nb\n` has, then let them run `trailing-newline`. Java's split without its -1 limit fails on `example-4`.
- **Counting from 1.** Ask which number the first line has. Let them run `first-line`: taking one away from 0 deletes the last line.
- **A newline after every line.** Adding one after each line that stays leaves an extra one at the end. Let them run `example-1`.
- **Skipping empty lines.** Dropping every empty piece loses real lines and shifts the numbers. Let them run `blank-line`.

## Prerequisites

- Strings, and the newline as one ordinary character.
- Lists: reading and deleting an item by its index.
