## Pattern

Prefix check: hold each word against the front of one string, and count the words that agree.

## Key insight

A word is a prefix exactly when all its letters agree with the letters at the front of `s`. One letter that differs rules it out, and so does being longer than `s`. Every entry of the list is checked on its own.

## Questions that lead there

1. Show `question`. Pick one word. Would you count it, and what did you look at to decide?
2. `fix` can be found inside `prefixes`. Is it a prefix?
3. If you write a word under `s`, where does its first letter go? What do you compare then?
4. So what do you do with the whole list? Show `walk`, then step through it.
5. Is it enough to look at the first letter or two? Show `late-miss`, and ask for the count before the last step.
6. What if a word is longer than `s`? Try `zz` with `s` equal to `z`.
7. What if we only asked whether `s` contains the word? Show `anywhere`, then step through it.
8. The same word is in the list twice. How much does it add? Show `once`, then step through it.
9. How many letters can this read for `n` words of at most `L` letters? Could any method read fewer when every word is a prefix?

## Traps

- **Looking anywhere in s.** Ask: "At which position did you find the word?" Step through the first wrong turn, then let them run `substring-trap`.
- **Counting a repeated word once.** Ask what the statement says about repeats. Step through the second wrong turn, then let them run `repeat-trap`.
- **Looking at the first letter only.** Ask where the word god first differs from gopher. Let them run `example-2`.
- **Stopping when the shorter string runs out.** Every letter that was compared agrees, but the word has letters left. Let them run `longer-than-s`.

## Prerequisites

- Reading a letter of a string by its position.
- Counting the words that agree while looping over a list.
