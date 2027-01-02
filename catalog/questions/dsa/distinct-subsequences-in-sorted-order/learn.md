## Pattern

Backtracking without repeats: build the text one letter at a time, and in each place try each different letter once. Sort at the end.

## Key insight

Whatever can follow a later copy of a letter can also follow its first copy. So when a letter was already tried in a place, its later copies there can only repeat texts.

## Questions that lead there

1. Show `question`. The string has two `a`s. Why is `a` returned only once?
2. How would you list every subsequence if you didn't mind repeats? Show `all-choices`, then step through it.
3. Which box is crossed out? Which position did it keep, and which did the tinted box keep?
4. For twelve equal letters, how many texts does this build, and how many does it keep?
5. Now build a text one letter at a time. Which letters may come next after the one you just took?
6. Show `once-each`, and step to the last step. What was already tried in that place?
7. Could the skipped `a` have started anything the first `a` didn't?
8. At the step that builds `aa`, the same last `a` was taken. What was different there?
9. Which text was found too late for the order we must return? What does that mean for the end of the code?
10. What if the code compared a letter only with the one right before it? Show `slips-in`, then step through it.

## Traps

- **Looking only one letter back.** Equal letters need not be neighbours. Ask what was tried in this place before, then let them run `adjacent-dedupe-trap`.
- **One set for the whole search.** A letter tried in one place may still be right in the next. Ask where the second z of zz goes, then let them run `example-3`.
- **Returning the texts in the order found.** For the string ba, ask which text is built first, a or b. Then let them run `unsorted-pair`.
- **Sorting the letters of the string first.** It puts equal letters together but changes the subsequences. Let them run `unsorted-pair` and look for ba.
- **Losing the empty string.** Ask what text there is before any letter is taken. Let them run `one-letter`.

## Prerequisites

- Recursion that takes a letter, calls itself, then tries the next one.
- A set, to remember what was already seen.
- Comparing two strings letter by letter.
