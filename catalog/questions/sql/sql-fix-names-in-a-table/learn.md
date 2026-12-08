## Pattern

Reshaping each text value in a column into one fixed form, row by row.

## Key insight

A name has two parts: its first letter, and everything after it. Change each part on its own, then join them back into one value. Rules that look right on a long name can fail on a name with one letter or a name typed in capitals, so check those cases too.

## Questions that lead there

1. Take the name alice from the example. What should it look like after the change, letter by letter?
2. Which letter should change, and which letters should stay as they are or change in some other way?
3. What does your query do with Mina? Is that the right result?
4. What is left after the first letter of a name with only one letter?
5. How could you handle the first letter on its own, and the rest on its own, inside one query?
6. Once the two pieces are changed, how would you put them back into one value?
7. Which members must come back, and in what order?

## Traps

- **Changing only the first letter.** They fix the first letter and leave the rest as typed. Ask: what does your result give for JOSE in capitals? Let them run `all-caps-names`.
- **Dropping short names.** They filter out names with fewer than two letters. Ask: where does a one-letter member go in your result? Let them run `single-letter-name`.
- **Returning only the changed names.** They keep only the rows whose name changed. Ask: should a member whose name was already right appear in the result? Let them run `already-correct`.
- **Forgetting the mixed-case names.** They handle the first letter well but leave odd capitals inside a name. Ask: what does your result give for bRIAN? Let them run `mixed-case-names`.

## Prerequisites

- Selecting columns and filtering rows with WHERE.
- Reading a text value by position.
- Upper and lower case letters as separate values.
- Ordering rows by a key.
