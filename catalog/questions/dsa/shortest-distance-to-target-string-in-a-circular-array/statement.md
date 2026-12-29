You are given a list of words, `words`, and a string `target`. The list is circular: the word after the last one is the first word, and the word before the first one is the last word.

You start at position `start_index`. Each move takes you one place left or one place right around the circle. Return the fewest moves needed to reach a position whose word equals `target`.

The target may appear more than once. If the word at `start_index` is already the target, return 0. If `target` is not in `words`, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length, target.length <= 100`
- `words[i]` and `target` use only lowercase English letters.
- `0 <= start_index < words.length`
