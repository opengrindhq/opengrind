## Frequency counting with a hash map

To determine whether all distinct characters in `s` appear the same number of times, we need the occurrence count of each character that appears in `s`.

1. Count the occurrences of each character using a hash map or a frequency array of size 26.
2. Inspect the frequencies of all characters that appeared (ignoring unused characters with count `0`).
3. Compare every non-zero frequency to the first one encountered. If all non-zero counts are identical, return `true`; otherwise, return `false`.

On the first example, with `s = "tattletale"`:

We tally each character's count:

| Character | Occurrences |
|---|---|
| `'t'` | 4 |
| `'a'` | 2 |
| `'l'` | 2 |
| `'e'` | 2 |

Comparing the counts, `'t'` appears 4 times while `'a'` appears 2 times (`4 != 2`). Because the frequencies are not all equal, the function returns `false`.

### Complexity

- **Time:** `O(n)`, where `n` is the length of `s`. We scan the string once to populate counts and then check at most 26 frequency entries.
- **Space:** `O(Σ) = O(1)` auxiliary space, since lowercase English letters have an alphabet size of at most `Σ = 26`.
