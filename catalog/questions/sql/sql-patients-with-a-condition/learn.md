## Pattern

Finding the rows whose text holds a word that starts with a fixed prefix. The words are packed into one text value and separated by spaces.

## Key insight

Only the first word has nothing in front of it. If you add one space in front of the whole text, every word has a space before it. Then one test finds a word that starts with DIAB1: a space, then DIAB1, matched exactly as written.

## Questions that lead there

1. In the example, which enrollees have DIAB1, and where does it sit in each list?
2. Make up a list where DIAB1 is second. Would a test that only checks the start of the text still find it?
3. Could DIAB1 sit inside a longer word, such as XDIAB1? Does that word start with DIAB1?
4. What about DIAB10? Which part of that word decides whether it counts?
5. Every word after the first has something in front of it. What is that thing, and can the first word get it too?
6. Once every word has a space in front, what single test finds the words that start with DIAB1?
7. Should diab1 pass that test? How should the comparison treat small letters against capitals?

## Traps

- **Testing only the start of the list.** Ask: "Where else can DIAB1 sit in a list?" Let them run `later-position`.
- **Matching DIAB1 anywhere in the text.** Ask: "Does XDIAB1 start with DIAB1?" Let them run `inside-another-code`.
- **Matching only the whole word DIAB1.** Ask: "Is DIAB10 a code that starts with DIAB1?" Let them run `longer-code`.
- **Ignoring capitals.** Ask: "Is diab1 the same code as DIAB1?" Let them run `letter-case`.

## Prerequisites

- Searching inside a text value, and putting two texts together.
- How NULL behaves in a comparison, and why a WHERE clause leaves out a row whose test is not true.
- Matching text exactly, with capitals and small letters kept apart.
