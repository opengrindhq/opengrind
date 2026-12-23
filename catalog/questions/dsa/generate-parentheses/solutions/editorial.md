## Filter every string of the right length

Writing one well-formed string is easy. Writing all of them, with none missed and none twice, needs a system.

The simplest system is to write every string of `2n` characters, each one `(` or `)`. Then keep the well-formed ones. To test a string, read it from the left with a balance: openings so far, minus closings. If the balance drops below 0, a `)` came with no `(` before it. If it ends above 0, some `(` was never closed.

The picture below does this for two pairs. Watch how each rejected string fails: a `)` comes too early, or a `(` is left open.

<figure data-figure="every-string"></figure>

It is correct, because every string is tried once. But each character doubles the number of strings, so there are `4^n` of them. For `n = 8` that is 65,536 strings to find 1,430 answers. Reading each one takes up to `2n` steps, so the time is O(4^n × n). The extra space is O(n), for the string being read.

Look at `)(((` in the picture. It was lost at its first character, yet the whole string was written before anyone checked.

## Backtracking with two counts

Check before adding a character, not after the string is full. Two counts are enough: how many `(` are used, and how many `)`.

- A `(` may be added while fewer than `n` are used.
- A `)` may be added while fewer `)` than `(` are used. Then some `(` is still waiting for it.

The picture below builds the strings for two pairs. Left adds a `(`, right adds a `)`. Watch the crossed-out boxes: those strings are never built, and nothing grows under them.

<figure data-figure="two-counts"></figure>

Filtering wrote 16 strings and threw 14 away. The five crossed-out boxes rule out those same 14. The first one alone, a `)` at the start, removes half of them.

This is backtracking: make a choice, go deeper, then come back and try the other choice. The Python and JavaScript code passes a new string down, so there is nothing to take back. The C++ and Java code shares one buffer, so each call removes its character before the next choice.

### Why it's correct

Every full string is well-formed. The second rule never lets a `)` come without a waiting `(`. A full string has at most `n` of each kind and `2n` characters, so the two counts are equal.

No answer is missed. Every start of a well-formed string obeys both rules, so the search never cuts one off. None comes twice, because two branches differ in the character where they split.

A near-miss is to allow a `)` while fewer than `n` are used. For `n = 2` that returns six strings, and four of them are wrong, such as `)(()`.

### Cost

No branch is wasted. Any string built can be finished: add the spare `(`, then close whatever is waiting. So the work follows the number of answers, `C_n`, known as the Catalan number. For `n = 8` there are 1,430 answers and 6,917 calls.

The number of calls stays within a small multiple of `C_n`, and each call copies at most `2n` characters. That is O(n × C_n) time.

The calls go `2n` deep. With one shared buffer the extra space is O(n), not counting the answer. Passing a new string to each call can keep `2n` strings alive at once, which is O(n²).
