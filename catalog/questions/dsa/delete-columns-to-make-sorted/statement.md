You are given `strs`, a list of n words, all of the same length. Stack them one above another, so that word i is row i of a grid with one letter in each cell. Read each column of that grid from top to bottom.

<figure data-figure="question"></figure>

A column is in order when no letter comes earlier in the alphabet than the letter above it. Equal letters are fine. Any other column is out of order.

Delete every out-of-order column, and return how many columns you deleted.

## Constraints

- 1 <= n <= 100, where n is the number of words
- 1 <= length of each word <= 1000
- Every word uses only the lowercase letters a to z
