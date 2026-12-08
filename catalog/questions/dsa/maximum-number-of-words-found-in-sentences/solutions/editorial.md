## Split each sentence into words

Split every sentence on its spaces, measure the list of words, and keep the largest length. This is correct. It touches every character once, but it builds a list of words for each sentence just to count them.

## Count the spaces and add one

Since words are separated by single spaces, a sentence with `k` spaces has `k + 1` words. For each sentence, count the spaces, add one, and keep the largest value seen. Counting a sentence reads each of its characters once, so the whole list takes O(total length) time and O(1) extra space.

Walk through `["red fish", "blue", "one two three four"]`:

| Sentence | Spaces | Words | Largest so far |
|---|---|---|---|
| `red fish` | 1 | 2 | 2 |
| `blue` | 0 | 1 | 2 |
| `one two three four` | 3 | 4 | 4 |

Every sentence was checked, including the last one, and the answer is 4.
