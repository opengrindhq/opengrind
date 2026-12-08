Each element of the input is one line of text holding a record of a person on a school roster. The line has three fields separated by single commas, with no spaces around the commas: a whole-number identifier, a display name, and a department label. A name may contain spaces.

Pick out every entry whose department label is exactly `Foundry`. The comparison is case-sensitive, so `foundry` is not a match. The label is everything after the second comma, so a longer label such as `Foundry Shop`, or a label with a trailing space, is not a match either.

Return one output line per chosen entry, in the order the entries appear, in the form `ID: <id>, Name: <name>, Branch: Foundry`, where the ID and name are copied unchanged and no angle brackets are printed. If nothing is chosen, return the single line `No students found in the Foundry branch.`

## Constraints

- `0 <= records.length <= 100000`
- Each record has exactly two commas, and its ID is written without leading zeros.
- `1 <= ID <= 10^9`
- Each name has between 1 and 30 characters.
