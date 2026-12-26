In Morse code, each letter is written as a short string of dots (`.`) and dashes (`-`). The codes for `a` to `z`, in order, are:

`.-`, `-...`, `-.-.`, `-..`, `.`, `..-.`, `--.`, `....`, `..`, `.---`, `-.-`, `.-..`, `--`, `-.`, `---`, `.--.`, `--.-`, `.-.`, `...`, `-`, `..-`, `...-`, `.--`, `-..-`, `-.--`, `--..`

The code of a word is the codes of its letters joined in order, with nothing between them. For example, `tea` is `-`, then `.`, then `.-`, which joins to `-..-`.

You are given a list of words, which may repeat. Return how many different codes the words produce. Two different words can have the same code, and that code counts once.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 12`
- Each word uses only the lowercase letters `a` to `z`.
