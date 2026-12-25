## Pattern

One pass with a stack of the text left so far: add each letter, and cut when the top letters spell the part.

## Key insight

A copy is complete only when its last letter lands. So after each letter, the top of the stack is the only place a new copy can be. That holds for copies a cut creates too, because the next letter lands right beside what the cut left.

## Questions that lead there

1. Show `question`. Which copy goes first, and what stands side by side after the cut?
2. What if you just do what the question says? Show `cut-by-cut`, then step through it.
3. There was only one copy at the start. Where did the second one come from?
4. After a cut, which letters does the search read again for nothing?
5. Now read s only once, and keep the text left so far. When a letter lands, where must a new copy end?
6. So how many letters do you need to look at after each one? What structure adds and removes at one end? Show `check-the-top`, then step through it.
7. When a copy is cut, what does the next letter land beside?
8. After a cut, do you need to check the stack again? Why not?
9. Two copies share a letter. Which one does the stack cut, and is it the leftmost? Show `shared-letter`, then step through it.
10. Could the first version just search on from where the copy was? Show `never-looks-back`, then step through it.

## Traps

- **One replace.** Ask: "After the first cut, does a new copy form? Does one pass see it?" Let them run `cut-creates-match`.
- **Searching on from the cut.** Ask: "Can the new copy start before the place you search from?" Let them run `cut-creates-match`.
- **Cutting the last copy instead of the first.** Ask: "Two copies share a letter. Which one does the rule cut?" Let them run `shared-c`.
- **Checking before the letter is added.** Ask: "What if the very last letter completes a copy?" Let them run `one-letter-match`.
- **Removing one letter instead of the whole copy.** Ask: "How many letters does a cut take?" Let them run `whole-word-match`.

## Prerequisites

- Strings, and comparing a slice of one with another string.
- A list you can add to and take from at one end.
