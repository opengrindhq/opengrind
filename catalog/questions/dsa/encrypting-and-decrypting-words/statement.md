You get three lists to build a cipher object: `keys`, a list of distinct lowercase letters; `values`, where `values[i]` is the two-letter code for `keys[i]`; and `dictionary`, a list of allowed words. Several keys may share the same code.

Build an object with two operations.

- `encrypt(word1)` replaces each letter of `word1` with the code of its key and joins the codes in order. If a letter of `word1` is not one of the keys, return the empty string.
- `decrypt(word2)` treats `word2` as a list of two-letter blocks. A dictionary word counts when it has one letter per block, each letter is a key, and that key's code equals the block. Return how many dictionary words count.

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
