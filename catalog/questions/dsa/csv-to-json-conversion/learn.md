## Pattern

Split and zip: cut the text into lines, cut each line into fields, and match two lists by place.

## Key insight

A field's place in its row is the only thing that says which name it has. So cut the header and the row the same way, keep every empty field, and take the name at the same place. Lines with nothing on them hold no fields, so drop them first.

## Questions that lead there

1. Show `question`. Which part of the text appears more than once in the answer?
2. The text is one long string. Where would you cut it first?
3. What is the last piece when the text ends with a newline? Show `blank-rows`, then step through it.
4. Why does an empty piece turn into an object, and not into nothing?
5. Which pieces should be kept, and is `cup,` one of them? Show `keep-lines`, then step through it.
6. You are holding the second field of a row. How do you know its name?
7. How many times does the header need to be cut? Show `pair-up`, then step through it.
8. What does the object look like when a field is empty?
9. How do you get commas between the objects, but none after the last one?
10. The header has one very long name and there are thousands of rows. How long is the answer?

## Traps

- **Treating every piece after the header as a row.** Ask: "What is left after the last newline?" Let them run `trailing-newline`.
- **Removing only the newline at the end.** Ask: "Can a blank line be anywhere else?" Let them run `blank-line-middle`.
- **Losing empty fields when splitting.** Ask: "How many fields does a row have when it ends in a comma?" Let them run `empty-edges`.
- **Calling a row blank because all its fields are empty.** Ask: "How many characters are on a line that is just a comma?" Let them run `only-empty-fields`.
- **Turning values into numbers.** Ask: "What happens to 007?" Let them run `leading-zeros`.
- **Keeping the pairs in a map that sorts its keys.** Ask: "In what order do the keys come out?" Let them run `header-order`.
- **Adding a comma after every object, then cutting off the last character.** Ask: "What gets cut when there are no objects?" Let them run `header-only`.

## Prerequisites

- Splitting a string on a character, and joining a list with commas.
- Walking two lists of the same length with one position.
