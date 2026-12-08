## Compare each word's leading letters

A word has the prefix at its start exactly when its first letters are the prefix. So for each word, take as many letters from the front as the prefix has, and compare them with the prefix. If they match, count the word. If a word is shorter than the prefix, its slice is shorter than the prefix too, so the two can never be equal and the check fails cleanly.

On the first example, `words = ["mint", "minute", "remind", "mini"]` with `pref = "min"`, the prefix has 3 letters:

| Word | First 3 letters | Matches min? |
|---|---|---|
| mint | min | yes |
| minute | min | yes |
| remind | rem | no |
| mini | min | yes |

The count is 3.

The check does one comparison of up to 100 letters for each of up to 100 words. That is O(n * m) time, where n is the number of words and m is the length of the prefix, and it needs only the counter, so O(1) extra space.

Searching anywhere in the word overcounts, since matches in the middle do not count. Comparing only the first letter also overcounts, because it ignores every letter after the first.
