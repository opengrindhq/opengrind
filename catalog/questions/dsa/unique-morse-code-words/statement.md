Each letter of the English alphabet has a Morse code, a string made of dots (`.`) and dashes (`-`). The codes for `a` to `z`, in order, are:

`.-`, `-...`, `-.-.`, `-..`, `.`, `..-.`, `--.`, `....`, `..`, `.---`, `-.-`, `.-..`, `--`, `-.`, `---`, `.--.`, `--.-`, `.-.`, `...`, `-`, `..-`, `...-`, `.--`, `-..-`, `-.--`, `--..`

The code of a word is the codes of its letters joined in order, with nothing between them. For example, the word `tea` gives `-` for `t`, then `.` for `e`, then `.-` for `a`, which joins to `-..-`.

Given a list of words, return how many different codes the words produce. Two words count as the same when their codes match, even if the words themselves are different.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 12`
- Each word uses only the lowercase letters `a` to `z`.
