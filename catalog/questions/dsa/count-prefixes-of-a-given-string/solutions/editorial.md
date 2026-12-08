## Check each word against the start of s

A word is a prefix of `s` exactly when its letters match the first characters of `s`, letter for letter. So the check is simple: take as many characters from the front of `s` as the word has, and compare the two.

A word longer than `s` can never match, because there are not enough characters to compare. Python's `startswith` handles that case by itself. The other languages use an explicit length check, or a comparison that stops at the end of `s`.

Every word is checked once, and each check reads at most ten characters. With `n` words that is O(n * L) time, where `L` is the longest word, which is at most 10 here. The space used is O(1) beyond the input.

Take `words = ["p", "pre", "prefix", "fix", "x"]` and `s = "prefixes"`:

| Word | Front of s, same length | Match? |
|---|---|---|
| p | p | yes |
| pre | pre | yes |
| prefix | prefix | yes |
| fix | pre | no |
| x | p | no |

Three words match, so the answer is 3.

The list has at most 1000 words and each word at most 10 letters, so checking every word is quick. A word that appears twice is checked twice and counted twice, as the statement asks.
