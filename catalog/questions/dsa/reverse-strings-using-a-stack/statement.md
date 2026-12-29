You are given a list of words, `strings`. Return a list with each word reversed, letter by letter. Keep the words in the same order.

<figure data-figure="question"></figure>

Build each reversed word with a stack: put the letters on it one at a time, then take them back off. The tests check only the list you return.

Letters keep their case. A word may repeat, and a word that reads the same both ways comes back unchanged.

## Constraints

- `1 <= strings.length <= 10`
- `1 <= strings[i].length <= 10^4`
- Every word holds only English letters, upper and lower case.
