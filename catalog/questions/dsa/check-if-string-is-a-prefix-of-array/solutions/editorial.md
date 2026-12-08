## Walk the words along the target

Keep one position in the target, starting at the beginning. Take the words in order. For each word, check that the target has exactly that word at the position. If it does, move the position past the word. If it doesn't, the answer is no, because a prefix string has to be built from the first words with nothing skipped.

When the position reaches the end of the target after a word, the answer is yes. The words used so far make the target exactly.

Each letter of each word is compared at most once, so the time is O(total length of the words), and the extra space is O(1).

Checking only the first word is not enough. Every word up to the last one used must match, in order.

## Walk through an example

Take `s = "cookiejar"` and `words = ["cook", "ie", "jar", "tin"]`.

| Word | Position before | Does it match at that position? | Position after |
|---|---|---|---|
| cook | 0 | yes, the target starts with cook | 4 |
| ie | 4 | yes, the target has ie at position 4 | 6 |
| jar | 6 | yes, the target ends with jar | 9 |

The position is now 9, the end of the target, so the answer is `true`. The word tin is never needed.
