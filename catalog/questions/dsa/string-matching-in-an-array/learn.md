## Pattern

Substring matching over all pairs: look for each word in every other word, and keep it at the first one that holds it.

## Key insight

A word is in the answer exactly when some different word holds it. Call that word a host. The word may sit anywhere in its host, and the host may be anywhere in the list. So each word is looked for in all the others, and one host is enough.

## Questions that lead there

1. Show `question`. Pick one word. Is it in the answer, and what did you look at to decide?
2. Does it matter where in the host the word sits? Does it matter where in the list the host is?
3. Show `every-pair`, then step through it. When can we stop looking for a word's host? When are we sure it has none?
4. Every word holds itself. What would happen if we didn't skip that?
5. `og` sits in two of the words. How many times should it be listed?
6. Is it enough to ask whether another word starts with ours? Show `front-only`, and ask which words should be kept before the last step.
7. Could the inner loop start just after the outer one? Show `later-only`, then step through it.
8. How many letters can this compare, for n words of up to L letters?

## Traps

- **Looking only at the front of each other word.** Ask where "art" sits in "start". Step through the first wrong turn, then let them run `middle-match`.
- **Looking only at later words.** Ask what happens when the host is listed first. Step through the second wrong turn, then let them run `shrinking-chain`.
- **Trying a word on itself.** Ask what a list with one word should return. Let them run `solo-word`.
- **Going on after the first host.** Ask how often a word with two hosts is listed. Let them run `two-hosts`.

## Prerequisites

- Nested loops over a list of strings.
- Asking whether one string is inside another, in the language you use.
