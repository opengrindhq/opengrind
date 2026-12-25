## Pattern

Try every choice at each position, and take each choice back before trying the next one.

## Key insight

At each position, keep the letter or replace a run that starts there. After a number, only keeping is allowed. Then every way to keep or replace the letters gives exactly one form.

## Questions that lead there

1. Show `question`. What do the numbers in the forms stand for, and which form has two of them?
2. What if we picked one run for each form? Show `one-run`, then step through it. Which row is left, and why?
3. Would a second loop, for a second run, be enough for a longer word?
4. Stand at the first letter of a two-letter word. What are all the things you could do there? Show `choices`, then take its first steps.
5. When a run is replaced, where is the next choice made?
6. Stop at the box that holds only a number. What would a second number right after it read as? So what is allowed there?
7. After a form is saved, what must be taken off before the next line is tried?
8. Forget the numbers and ask which letters are kept. How many ways are there for three letters? Show `every-pattern`, then step through it.
9. Can two rows give the same form? So how many forms does a word of n letters have?

## Traps

- **One run in each form.** Ask: "Could the first and last letters both be replaced, with the middle kept?" Let them run `cloud`.
- **Runs that touch.** Ask what a one followed by a one reads as. Let them run `two-letters-st`.
- **A run that never reaches the end.** Ask whether the whole word can be one run. Let them run `one-letter`.
- **Not taking a piece back.** Ask what is still written when the next choice starts. Let them run `one-letter`.
- **Going on from the wrong letter after a run.** Ask where the word continues once two letters are replaced. Let them run `two-letters-mn`.

## Prerequisites

- A function that calls itself with a later position in the word.
- Adding to the end of a list and taking the last item off again.
