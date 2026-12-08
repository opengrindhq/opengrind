## Test each word for the letter

Go through the words in order. For each word, ask one question: does the letter appear anywhere in it? If yes, record that word's index. Return the recorded indices.

Each word can be answered by looking at its letters once. The total work is the number of letters across all the words, so this is O(L) time, where L is that total, and O(k) space for the k indices returned.

Take `words = ["apple", "banana", "cherry"]` with `x = "a"`:

| Index | Word | Contains `a`? | Recorded |
|---|---|---|---|
| 0 | apple | yes (the first letter) | yes |
| 1 | banana | yes (three times) | yes |
| 2 | cherry | no | no |

The answer is `[0, 1]`. The order here is the order of the words, but the statement allows any order.

Two details matter. A word counts once, however many copies of the letter it has. And the letter can sit anywhere in the word, not only at the start.
