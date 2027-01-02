Start with the word `a`. Apply each entry of the list `operations` to it, in order:

- `0` adds a copy of the whole word to its end.
- `1` also adds a copy to its end, but each letter of the copy is moved one step forward in the alphabet. After `z` comes `a`. The letters already in the word don't change.

The picture shows the first example. Each row is the word after one more operation.

<figure data-figure="question"></figure>

Return the `k`-th letter of the final word, counting from 1.

## Constraints

- `1 <= k <= 10^14`
- `1 <= operations.length <= 100`
- Each entry of `operations` is 0 or 1.
- The final word has at least `k` letters.
