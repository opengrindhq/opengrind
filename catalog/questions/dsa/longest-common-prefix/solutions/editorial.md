## Shrink the first word until every word starts with it

Take the first word as the candidate. For each other word, cut the candidate one letter at a time until that word starts with it. The candidate only gets shorter, so when the loop ends it is shared by every word.

This is correct. Each check scans the candidate again, so in the worst case it costs O(n × m²) time for n words of at most m letters, and O(m) space.

## Walk the columns and stop at the first mismatch

Read position 0 of every word. If any word is too short, or has a different letter, stop: the answer is what came before. If all agree, go to position 1, and so on. If every word agrees for the whole first word, that first word is the answer.

On the first example, `strs = ["interval", "internet", "intern"]`:

| Column | Letters | Result |
|---|---|---|
| 0 | i, i, i | same, continue |
| 1 | n, n, n | same, continue |
| 2 | t, t, t | same, continue |
| 3 | e, e, e | same, continue |
| 4 | r, r, r | same, continue |
| 5 | v, n, n | differ, stop |

The first five letters are the answer: `inter`.

Each letter is read at most once, so the time is O(S), where S is the total number of letters. The only extra space is the answer.
