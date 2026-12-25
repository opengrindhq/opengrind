## Pattern

Two pointers, one in each list, both moving one letter at a time. Each list's cuts are handled on their own.

## Key insight

A cut says nothing about the text. The pieces already hold the letters in the right order, so compare the lists letter by letter. Each list keeps its own position, a piece and a letter in it, and nothing has to be joined.

## Questions that lead there

1. Show `question`. What full text does each list give?
2. What is the simplest way to compare them? Show `join`, then step through it.
3. What did we have to store to do that?
4. Could we compare the pieces in pairs instead? Show `paired`, then step through it. Why is its answer wrong?
5. When two joined strings are compared, how many letters of each do you look at in one moment?
6. Where is that letter before anything is joined? What two numbers say where it is?
7. You compared the last letter of a piece. Where is the next letter of the full text?
8. Does the other list have to change piece at the same moment? Show `letters`, then step through it.
9. Why do the two letters compared always share a place in the full texts?
10. What if two letters differ? Show `differ`, then step through it.
11. One list is used up and the other still has letters. What do you return?

## Traps

- **Comparing the pieces in pairs.** Ask: "Do both lists have to be cut in the same places?" Let them run `uneven-cuts`.
- **Needing the same number of pieces.** Ask: "Does one more cut change the text?" Let them run `uneven-counts`.
- **No check at the end.** Ask: "Which letters did the loop never compare?" Let them run `prefix-only`, then `first-is-longer`.

## Prerequisites

- Reading a string by position, and a list of strings.
- Keeping two positions during one loop.
