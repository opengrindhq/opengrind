## Pattern

Build the answer for the whole string from the answers for its prefixes, its first few letters, shortest first. This is dynamic programming.

## Key insight

The last letter of a prefix is either left over or the end of a taken word. Both cases need only the best answer for a shorter prefix, so one saved number for each prefix is enough.

## Questions that lead there

1. Show `question`. Which words would you take here, and which letters are left over?
2. Would you always take the longest word that starts here? Show `longest`, then step through it. What did the first word use up?
3. No single choice is safe. At one position, what are all the choices, and what does each cost?
4. Show `tries`, then step through it. What does the number in each box mean?
5. What do the two orange boxes have in common? Does the answer from position 3 depend on how we got there?
6. If you keep one number for each prefix, what are the two ways its last letter can end up?
7. If a word ends there, which shorter prefix do you read, and why is nothing added?
8. What is the answer for no letters at all?
9. Show `boxes`, then step through it. Why is every box we read already final?
10. At the last box a word ends, but it isn't taken. Why not?
11. How many pairs of a start and an end are there, and what does checking one cost?

## Traps

- **Taking the longest word first.** Ask: "Which letters does the long word use that another word needs?" Let them run `overlap-trap`.
- **Marking every letter inside any match.** Ask: "Can two overlapping words both be pieces of one split?" Let them run `coverage-trap`.
- **Taking a word whenever one ends here.** Ask: "Which letters are stranded before that word?" Let them run `word-not-worth-taking`.
- **Forgetting to leave a letter over.** Ask what the answer is when no word matches anywhere. Let them run `nothing-matches`.
- **Using each word only once.** Ask: "Does the statement limit how often a word is used?" Let them run `repeated-letter`.

## Prerequisites

- Substrings, and positions in a string.
- A set, for checking quickly whether a piece is a word.
- A function that calls itself on a smaller part of its input.
