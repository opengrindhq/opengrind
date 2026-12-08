You get `n` strings, all the same length. You may delete any set of columns. A column is deleted from every string at once.

After the deletions, every string must be in non-decreasing order. That means each letter comes no later in the alphabet than the letter after it, and equal letters are fine.

Return the fewest columns you have to delete.

## Constraints

- `1 <= n <= 100`
- `1 <= strs[i].length <= 100`, and every string has the same length.
- Each string holds only lowercase English letters.
