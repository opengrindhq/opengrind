## Pattern

Rewriting a text value in every row, when different parts of the text need different changes: cut it into parts, change each part, and join them again.

## Key insight

A name has two parts, its first letter and everything after it. `UPPER` is right for the first part and `LOWER` is right for the second, but each of them changes a whole text. So cut the name first, give each part its own function, and join the two. A name with one letter needs no special case, because its second part is an empty text.

## Questions that lead there

1. Four members typed ZOE, eli, Ng and h. What should each name come back as? (picture: meet)
2. Suppose you give the whole name to `UPPER`. Which letters come out right, and which come out wrong? What about `LOWER`? (picture: whole-name)
3. Each function is right for one part of the name. How would you take out the first letter, and then everything after it? (picture: cut)
4. What is left after the first letter of h? Is it NULL, or a text with no letters? (picture: cut)
5. Make the first letter a capital and join the rest as it was typed. Which of the four names is still wrong, and why? (picture: first-only)
6. What must happen to the rest before you join it? What does that do to a rest that is small already? (picture: both)
7. Would you leave out names that didn't change, or names with one letter? Who goes missing each time? (picture: every-row)
8. Read the final rows aloud. Does every member appear once, and what fixes their order? (picture: answer)

## Traps

- **Changing only the first letter.** The rest stays as typed, so a name in all capitals doesn't change at all. Ask: "What does your query give for JOSE?" Let them run `all-caps-names`.
- **Dropping short names.** A filter keeps only names with two or more letters. Ask: "Where does a member with a one-letter name go in your result?" Let them run `single-letter-name`.
- **Returning only the changed names.** A filter compares the new name with the old one and drops the equal ones. Ask: "Ada's name was right from the start. Should Ada be in the result?" Let them run `already-correct`.

## Prerequisites

- Selecting columns from one table and giving a column a name.
- Calling a function on a column, once for each row.
- Knowing that an empty text and NULL are different things.
- Ordering a result with ORDER BY.
