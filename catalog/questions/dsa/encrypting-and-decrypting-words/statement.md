You get three lists to build a cipher object.

- `keys` is a list of distinct lowercase letters.
- `values[i]` is the two-letter code for `keys[i]`. Several keys may share the same code.
- `dictionary` is a list of distinct words.

Build an object with two operations.

- `encrypt(word1)` replaces each letter of `word1` with its code and joins the codes in order. If any letter of `word1` is not a key, return the empty string.
- `decrypt(word2)` cuts `word2` into two-letter blocks, from the start. A dictionary word fits when it has one letter per block, every letter is a key, and each letter's code equals its block. Return how many dictionary words fit, which can be 0.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= keys.length == values.length <= 26`
- `values[i].length == 2`
- `1 <= dictionary.length <= 100`
- `1 <= dictionary[i].length <= 100`
- `keys` and `dictionary` have no repeated entries.
- `1 <= word1.length <= 2000`
- `2 <= word2.length <= 200`
- `word2.length` is even.
- Keys, codes, dictionary words, `word1` and `word2` use only lowercase English letters.
- At most 200 calls to `encrypt` and `decrypt` are made in total.
