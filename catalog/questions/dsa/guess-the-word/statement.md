You are given a list of different words, `words`. Each has six lowercase letters. One of them is the secret.

To find it, call `master.guess(word)` with a six-letter word. It returns how many places hold the same letter in the guess and in the secret. Guessing the secret returns `6`.

<figure data-figure="question"></figure>

Each test sets a limit on the number of guesses. A guess counts even if its word is not in the list. The call returns `-1` if the word does not have six letters or if no guesses are left.

Guess the secret within the limit. Your function returns nothing: the test passes when one of your allowed guesses was the secret. Guessing the words in list order can run out of guesses.

## Constraints

- `1 <= words.length <= 100`
- Every word has exactly six lowercase letters, and no two words are the same.
- The secret is one of the words.
- The guess limit is between `10` and `30`.
