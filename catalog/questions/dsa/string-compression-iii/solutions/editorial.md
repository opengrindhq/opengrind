## Take capped runs from left to right

Each chunk of the output is decided by the letter at the current position and by the cap of nine. So the word can be read in one pass. Keep an index. At each step, take the letter there, and move the index forward while the same letter repeats, stopping after nine letters. Write the count and then the letter, and continue from where the index stopped.

A stretch longer than nine letters is split into several chunks, each of at most nine. The last chunk of a stretch can be shorter than nine, and a stretch of nine exactly is one full chunk.

On the second example, `word = "bbbaa"`:

| Index | Letter | Run taken | Written |
|---|---|---|---|
| 0 | b | bbb (3) | 3b |
| 3 | a | aa (2) | 2a |

The output is `3b2a`.

The cap matters on the first example, `word = "xxxxxxxxxxyz"`: the ten x's give `9x` and then `1x`, and the output is `9x1x1y1z`.

Each letter is read once, and each chunk is written once, so the time is O(n) where n is the length of the word. The output and the chunks take O(n) space.
