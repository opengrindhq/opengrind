## Pattern

Backtracking over the first piece, with the answer for each start kept. Every choice leaves a shorter string and the same question.

## Key insight

The ways to cut the letters from a position to the end depend only on those letters. So each start is worked out once, however many cuts reach it.

## Questions that lead there

1. Show `question`. Which words could be the first piece? What is left after each?
2. Can you tell which first word is right before cutting the rest? So what do you have to try?
3. After the first word, what question is left?
4. Show `calls` and step through it. When is a sentence saved? What happens after `hear`, and why?
5. Look under the two blue circles. What is the same? Do the words before position 4 change what can come after it?
6. What would a call have to return, so that a caller could reuse it?
7. Show `boxes` and step through it. What does the end of the string return, and why isn't it an empty list? What does box 8 hold?
8. At each step, which box is read, and what goes in front of its ways? What happens when `into` reaches 4 again?
9. If every piece is a word, how many sentences are there? Can any method avoid that?

## Traps

- **Using each word once.** Ask whether a word may come twice in one sentence. Let them run `repeat-word`.
- **Taking the longest word first.** Ask what happens to the shorter word that also fits. Let them run `longest-first-trap`.
- **Returning an empty list at the end of the string.** Ask what the last word is put in front of. Let them run `one-letter`.
- **Not keeping a dead end.** An empty box is an answer too. On `example-4`, ask how many times the plain search tries start 8, and what keeping its empty box would save.

## Prerequisites

- Recursion, and the base case that stops it.
- A set for quick word checks, and a map for kept answers.
- Slicing a string by start and end position.
