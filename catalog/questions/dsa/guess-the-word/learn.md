## Pattern

Narrow a list of possible answers with guesses that each return a count. Choose every guess by its worst case, which is called minimax.

## Key insight

Words that would give the same reply stay possible together. So the best guess is the one whose largest group of equal replies is smallest.

## Questions that lead there

1. Show `question`. The reply is 2. Which letters does it count, and does it say which places they are in?
2. Guess `gutter` and get 2. Could a word that shares 1 place with `gutter` be the secret? Could one that shares 4?
3. So which words stay after any reply? Show `list-order`, then step through it.
4. What did the first guess, `temple`, rule out? Why so little?
5. Before guessing, can you work out which reply each word would give if it were the secret?
6. Words with the same reply form a group. If you don't know which reply will come, which group should you plan for?
7. Which word would you guess, then? Show `choose`, then step through it.
8. What do you do after the reply? Show `best-split`, then step through it.
9. When do you stop, and why must the list get shorter after every wrong guess?

## Traps

- **Guessing in list order.** Ask how many words the first guess is sure to rule out. Let them run `greedy-trap`.
- **Keeping words that share at least the reply.** Ask how many places a guessed word shares with itself, and whether it should stay. Let them run `secret-last`.
- **Skipping the guess when one word is left.** Knowing the secret isn't enough: it must be guessed. Let them run `one-word`.

## Prerequisites

- Counting the places where two strings hold the same letter.
- Counting how often each value appears.
- Filtering a list by a condition.
