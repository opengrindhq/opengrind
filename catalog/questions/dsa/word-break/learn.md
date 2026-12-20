## Pattern

Deciding whether a string can be cut into words from a list, where each answer is built from answers for shorter parts of the string.

## Key insight

Every cut of a prefix ends with a word. Take that last word away, and what is left is a cut of a shorter prefix. So the answer for the first `end` letters is true when some last piece of at most `longest` letters is a word and the prefix before it can be cut. Fill those answers from the front, starting with true for no letters.

## Questions that lead there

1. Show `question`. Can a word be used twice? Must every letter be in some piece?
2. Would you take the longest word that fits at the front? Show `longest`, then step through it. Why does it fail, and can it go back?
3. If you try every word at the front, what question is left about the rest of the string?
4. Write that as a function that calls itself, with the start as its argument. What does it answer when nothing is left?
5. Show `calls`, then step through it. Which starts are asked more than once? How many times would a long run of a's be asked about?
6. Does the answer for a start depend on how the search got there? What could you keep?
7. Show `memo`, then step through it. Why keep the false answers too?
8. Now look at the last piece instead of the first. What is left when you take it away?
9. What is the answer for no letters at all, and why? How far back from `end` do you need to look?
10. Show `table`, then step through it. Which boxes does each step read, and why are they already final?
11. What does each step cost, and how many steps are there?

## Traps

- **Taking the longest word first.** Ask: "What does abc leave behind in abcd, and can that choice be undone?" Let them run `longest-first-trap`.
- **Taking the shortest word first.** Ask: "Can a short word block a longer one that covers more?" Let them run `shortest-first-trap`.
- **Using each word once.** Ask: "Does the statement limit how often a word is used?" Let them run `reuse-same-word`.
- **Searching with no memory.** Ask: "How many times is the same start asked on 299 a's then a b?" Let them run `exponential-trap`.
- **Forgetting the empty prefix.** Ask: "If no box starts true, can any box become true?"

## Prerequisites

- Substrings and positions in a string.
- A function that calls itself on a smaller part of its input.
- A set, for checking quickly whether a piece is a word.
