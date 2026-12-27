You are given `strs`, a list of n words, all of the same length. Stack them one above another, so that each word is a row of letters. Column c then holds the letter at position c of every word.

<figure data-figure="question"></figure>

You may delete any set of columns. Deleting a column removes that letter from every word. The letters left in each word keep their order.

Afterwards the words must be in dictionary order from top to bottom, without moving any word. Each word must come before the next one or be equal to it.

Return the fewest columns you must delete. It can be 0. Deleting every column is allowed, because empty words are equal.

## Constraints

- 1 <= n <= 100, where n is the number of words
- 1 <= length of each word <= 100
- Every word uses only the lowercase letters a to z
