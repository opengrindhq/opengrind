One word from `words` is a secret. All the words have six lowercase letters and are different from each other. The secret is in the list.

You can call `master.guess(word)` with any six-letter word. It returns how many of the six positions hold the same letter as the secret, so a guess of the secret returns `6`. It returns `-1` if the word does not have six letters, or if you have already used up your guesses. A guess counts against the limit whether or not the word is in the list.

Each test gives a limit on the guesses. Find the secret within it, using a plan rather than trying every word in order; the tests are built so that a sensible plan fits in the limit, but guessing in list order may not. Your function returns nothing; the result is read from the master, and the test passes when you guessed the secret within the limit.

<figure data-figure="question"></figure>

## Constraints

- The list has between `1` and `100` words.
- Every word has exactly six lowercase letters.
- The secret is one of the words.
- The guess limit is between `10` and `30`.
