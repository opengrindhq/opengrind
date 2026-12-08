## Replace every dot

The rewritten address is the same text with each dot swapped for the bracketed dot. Nothing else changes: the digits stay in place, and the number of parts stays the same.

So one pass over the address is enough. Copy each character as it is, except that a dot is written as `[.]`. Or, in most languages, a single replace call over the whole string does the same job.

Take the address `100.50.0.25`. It has three dots, so the output gets three brackets added:

| Input so far | Output so far |
|---|---|
| `100` | `100` |
| `100.` | `100[.]` |
| `100.50.` | `100[.]50[.]` |
| `100.50.0.` | `100[.]50[.]0[.]` |
| `100.50.0.25` | `100[.]50[.]0[.]25` |

The answer is `100[.]50[.]0[.]25`, which is 17 characters long: the 11 input characters plus two for each of the three dots.

Each character is looked at once and does constant work, so the time is O(n). The output is a new string of about the same length, so the space is O(n).
