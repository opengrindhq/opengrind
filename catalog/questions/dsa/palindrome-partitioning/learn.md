## Pattern

Backtracking: build an answer one piece at a time. Try each allowed piece, follow it to the end, then take it back out and try the next.

## Key insight

The first piece of a good cut is a palindrome at the front, and what is left is the same question on a shorter word. A front piece that is not a palindrome rules out every way that starts with it.

## Questions that lead there

1. Show `question`. What must be true of every piece, and what do we return?
2. How many ways are there to cut a word of three letters, good or bad? Show `every-cut`: the bottom row holds them all.
3. How many is that for 16 letters? What decides each gap?
4. From the first letter, which pieces could come first? Which of them are palindromes?
5. If you take one, what is left, and what is the question for it? Step `every-cut` until the first way is saved.
6. When the walk reaches the end of the word, what has to be saved?
7. After you save it, how do you get back to try a longer piece?
8. The walk meets a piece that is not a palindrome. Which ways can you cross out without building them? Step through the rest.
9. At the last step, what has happened to every way in the bottom row? What does that say about missing one?

## Traps

- **Only the longest piece.** Ask whether a shorter palindrome at the front could also start a good cut. Let them run `abba-trap`.
- **Matching ends.** Ask what makes a word a palindrome, besides its first and last letters. Let them run `abca-trap`.
- **Saving the list itself.** Ask what happens to a saved cut when the same list keeps changing. Let them run `all-same-short`.
- **Leaving a piece in.** Ask what the list of taken pieces holds when the next piece is tried, if the last one was never taken out. Let them run `two-same`.

## Prerequisites

- Recursion on a shorter input.
- Slicing strings, and comparing a string with its reverse.
