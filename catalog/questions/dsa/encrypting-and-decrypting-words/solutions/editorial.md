## Encrypt every dictionary word on each call

Encrypting is easy: each letter has one code. Decrypting is hard, because keys can share a code. The block `ok` could be a `c` or a `k`.

The tempting start is to work backwards and list every word a code could spell. Each block multiplies the choices. If all 26 letters share one code, just 10 blocks already have 26¹⁰ spellings, over 100 trillion.

But we only care about the dictionary, and it has at most 100 words. So turn the question round. Take a dictionary word and encrypt it. That needs no guessing, and the word fits exactly when its code is the one we were asked about.

The picture below runs both decrypt calls of the fourth example. Watch the table: the second call fills in the same words and the same codes as the first.

<figure data-figure="every-word"></figure>

A word such as `cart` has no code, because `r` is not a key. `encrypt` returns the empty string for it, and that never equals a real code.

This is correct, and at these limits it is fast enough. But every decrypt encrypts the whole dictionary again. That is O(total length of the dictionary) time per call.

## Encrypt every dictionary word once, then count by code

A word's code depends on the word and the keys. It doesn't depend on what decrypt is asked, so the code worked out for one call is right for all of them.

So do that work once, when the object is made. Encrypt each dictionary word, and keep a count for each code: how many words gave it. A table that finds a value by its key like this is called a hash map.

The picture below builds the counts. Watch `cat` and `kat` land on the same code.

<figure data-figure="build"></figure>

Now a decrypt is one lookup. The picture below makes the test's calls.

<figure data-figure="answer"></figure>

### Why it's correct

A word fits when it has one letter per block and each letter's code equals its block. Joined together, those codes are the word's own code. So a word fits exactly when its code equals `word2`, and the count stored under `word2` is the number of such words. If nothing is stored there, no word fits and the answer is 0.

Every code has two letters, so the blocks always line up. Two words can't give the same code by splitting it in different places.

### Where near-misses go wrong

- **One letter per code.** A reversed map from code to letter keeps only one of the letters that share a code. With `x` and `z` both coded `pq`, decrypting `pqrspq` should find `xyz`, `zyx` and `zyz`. The reversed map spells only `zyz` and returns 1, not 3.
- **Skipping a letter with no code.** In the fourth example, skipping the `r` in `cart` gives the code of `cat`. Then `okmeus` returns 3, not 2. Leave the whole word out.

### Cost

Building reads each letter of the dictionary once, so it is O(total length of the dictionary) time. The stored codes take the same order of space. An `encrypt` reads its word once, which is O(length). A `decrypt` also takes O(length) on average, because the lookup has to read `word2` to find its count.
