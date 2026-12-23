## Pattern

Finding the rows whose text holds a word that starts with a fixed prefix, when the words are packed into one text with spaces between them.

## Key insight

Every word after the first has a space in front of it. Put one space in front of the whole text, and the first word has one too. Then a single test finds the start of any word: a space, then DIAB1, with capitals compared exactly.

## Questions that lead there

1. Which of these five enrollees should be in the result, and which code decides it for each? (picture: wanted)
2. Suppose we look for DIAB1 anywhere in the text. Who gets in by mistake, and what is different about each of those two codes? (picture: capitals)
3. Joss wrote diab1. What must the comparison do with small letters and capitals to keep Joss out? (picture: capitals)
4. DIAB1 must start a code. If we ask that the text itself begins with DIAB1, who is missed? (picture: position)
5. What comes just before every code after the first? If we ask for that, then DIAB1, who is missed now? (picture: position)
6. How could you change the text so that the first code looks like all the others? (picture: padded)
7. Hana's list gets the added space too. Why does Hana still stay out? (picture: padded)
8. Ira's code is DIAB10. What may come after DIAB1 in the pattern, and what goes wrong if we ask for a space there? (picture: pieces)
9. Kai's form is blank. What does the test give for Kai, and what does WHERE do with that? (picture: answer)

## Traps

- **Testing only the start of the text.** A DIAB1 that is the second or third code is missed. Ask: "Where else in a list can DIAB1 be?" Let them run `later-position`.
- **Asking for a space before DIAB1 in the list as stored.** The first code has no space before it, so it is missed. Ask: "What is in front of the first code?" Let them run `later-position`.
- **Matching DIAB1 anywhere.** XDIAB1 gets in. Ask: "Does XDIAB1 start with DIAB1?" Let them run `inside-another-code`.
- **Matching only the whole code DIAB1.** DIAB10 is missed. Ask: "Does DIAB10 start with DIAB1?" Let them run `longer-code`.
- **Ignoring capitals.** diab1 gets in. Ask: "Is diab1 the same code as DIAB1?" Let them run `letter-case`.

## Prerequisites

- Filtering rows with WHERE, which keeps a row only when its test is true.
- Matching text against a pattern, and joining two texts together.
- NULL: joining a text to it, or comparing it with a pattern, gives NULL.
