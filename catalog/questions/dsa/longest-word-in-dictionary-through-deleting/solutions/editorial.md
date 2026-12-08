## Compare each word with s using a table

For one word, build a table of the longest common subsequence of `s` and the word. The word can be made from `s` exactly when that length equals the word's own length. Do this for every word, and keep the best one that passes.

This is correct, but the table is rebuilt for every word, and each table has a cell for every pair of positions. The time is O(k × n × L), for `k` words, `n` letters in `s` and word length `L`.

## Walk s once for each word

Deleting letters keeps the rest in order, so a word is made from `s` exactly when you can match its letters in order while reading `s` from left to right. Keep a pointer into the word. Read `s` once. Each time the letter under the reader equals the letter the pointer is on, move the pointer on. If the pointer reaches the end of the word, the word can be made.

Keep the best word so far. A word wins if it is longer, or if it is the same length and comes first alphabetically. Words that are shorter than the best so far are skipped without a walk.

Walk through example 1, with `s = "bcadx"` and the dictionary `["bad", "cab", "dx", "xa"]`:

| Word | Matched in s | Made? | Best after |
|---|---|---|---|
| bad | b at 0, a at 2, d at 3 | yes | bad |
| cab | c at 1, a at 2, then no b after 2 | no | bad |
| dx | not walked | skipped, shorter than bad | bad |
| xa | x at 4, then no a after 4 | no | bad |

The answer is `bad`.

Each dictionary word costs one walk over `s`, plus its own length. The total time is O(k × n + total word length), and the space is O(1) beyond the answer.
