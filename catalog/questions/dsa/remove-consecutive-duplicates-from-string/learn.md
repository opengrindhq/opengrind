## Pattern

One pass that builds the answer from left to right. Each letter is added or skipped after one look at the end of the answer.

## Key insight

Each run leaves one letter, so keep the first letter of the run and skip the rest. A letter is the first of its run when nothing is kept yet, or when it differs from the last letter kept.

## Questions that lead there

1. Show `question`. Where does each run start and end? Which letters would you keep?
2. Say you delete the extra letters from the string itself. What has to move after each deletion?
3. How many deletions does a run of 100,000 equal letters need?
4. Say you build the answer in a new list instead. Which letter of each run goes in?
5. You are reading one letter. What do you compare it with to know if a new run starts?
6. What do you do when the two are equal? And when they differ? Show `one-pass`, then step through it.
7. Why does the third b of a run get skipped, when the second b was never added?
8. What if a letter comes back after a different one? Show `every-letter-check`, then step through it.
9. What if you also took out the kept letter? Show `pair-cancels`, then step through it.
10. Are a and A equal here? Show `case-ignored`, then step through it.

## Traps

- **Checking every letter kept.** This loses a letter that comes back as a new run. Ask: "Are the two b's in abab side by side?" Let them run `global-trap`.
- **Dropping both letters.** This makes a run of two vanish. Ask: "How many letters should aa leave?" Let them run `pairs-cancel`.
- **Ignoring case.** This joins runs of different letters. Ask: "Are a and A the same letter here?" Let them run `case-trap`.
- **Reading the last letter kept too soon.** Ask: "What is the last letter kept when nothing is kept?" Without the empty check, Python and Java fail on the first letter of every test. Let them run `single-letter`, the smallest one.

## Prerequisites

- Reading a string one letter at a time.
- Building a result in a list or a string builder, and reading its last item.
