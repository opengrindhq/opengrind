You get `n` strings, all the same length. Write them one under another, and their letters line up in columns.

You may delete any columns, or none. A deleted column loses its letter in every string at once.

After the deletions, every string must be in non-decreasing order. That means each letter comes no later in the alphabet than the letter after it, and equal letters are fine.

<figure data-figure="question"></figure>

Return the fewest columns you have to delete.

## Constraints

- `1 <= n <= 100`
- `1 <= strs[i].length <= 100`, and every string has the same length.
- Each string holds only lowercase English letters.
