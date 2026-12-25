## Pattern

Backtracking: build a word one piece at a time, and take each piece back to try the next one.

## Key insight

Each letter of the string is its own piece. A word can only go wrong by using a piece twice, so only ever add an unused piece. Taking it back afterwards leaves the shared word as it was, ready for the next piece. Every ordering of the pieces is then one path through the choices.

## Questions that lead there

1. Show `question`. The string has three letters. How many words come back, and why are some of them the same?
2. How would you find every word with no cleverness at all? How many ways are there to put any of 8 letters in 8 positions?
3. Show `two-positions`. Which starts can never become a word? Step to the crosses.
4. So which pieces may the next position add? How many words does each start that is left grow into? Step to the green cells.
5. The word is full and saved. What must change before the next word? Show `take-back`, then step through it.
6. Why does a piece stop being grey once it is taken back? What would go wrong if it stayed grey?
7. How many choices does the first position have? The second? The last? So how many words do `n` letters have?
8. Now two letters are the same. Will any word come twice, and does the task want that? Show `choices`, then step through it.
9. Someone skips a letter equal to the one before it. What happens on two q's? Show `skip-equal`, then step through it.

## Traps

- **Keeping the words in a set.** Ask how many orderings aabb has, and how many different words. Let them run `two-pairs`.
- **Skipping a letter equal to the one before it.** Ask how many q's the word qq needs. Let them run `two-same-letters`.
- **Not marking a piece unused again.** Ask which pieces are left for the next word. Let them run `example-3`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- A list of flags that says which items are used.
- Adding to the end of a list and taking the last item off.
