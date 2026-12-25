## Table over both strings

An extra letter in the text may be a held key, or it may be a mistake. When the name has a double letter, it isn't even clear which typed letter belongs to which press.

We can try every way to split it up. Ask a small question: can the first `i` letters of the name give the first `j` typed letters? Call the answer `ok[i][j]`, and keep all the answers in a table.

If name letter `i` and typed letter `j` differ, the answer is no. If they are the same, there are two ways to get a yes:

- The typed letter is a **new press**. Then the letters before it, in both strings, must already work: `ok[i-1][j-1]`.
- The key was **still held**. Then the same name letters must already give the text without this letter: `ok[i][j-1]`.

The picture below fills the table for `heed` and `hheeed`. Watch which neighbour makes each cell true: green is a new press, blue a held key.

<figure data-figure="cells"></figure>

The last cell is the answer. This is dynamic programming: each answer is built from smaller ones.

It takes O(n·m) time and space, for a name of `n` letters and a text of `m`. Two strings of 1,000 letters need about a million cells. That works, but most cells never matter.

## Walk both strings once

Read the typed text from the left, and remember how much of the name is typed so far. Each typed letter can have only two reasons:

1. It is the next letter of the name.
2. It repeats the letter just before it, so the key was held.

If neither fits, the answer is `false`. No later letter can repair it.

The picture below walks the same strings as before. A green letter has an arrow to the name letter it types, and a blue one is a held key. Watch the second `e`, where both reasons fit.

<figure data-figure="walk"></figure>

With one position in each string, both moving forward, this is called two pointers.

### Why the name comes first

When both reasons fit, we count the letter for the name. Suppose we called it held instead. The name would still need that same letter, so another one would have to follow at once. Swap the two reasons: the first letter is the new press, and the second is held. The result is the same, so counting it for the name loses nothing.

### When the answer is false

There are two ways to fail. The first is a letter with no reason. In `popo`, typed for `pop`, the name is already finished and the last `o` follows a `p`.

<figure data-figure="stray"></figure>

The second is easy to forget. Every typed letter can have a reason while the name is still unfinished. So the last line checks that the whole name was typed.

<figure data-figure="unfinished"></figure>

Counting letters misses the first kind of mistake. For the name `ab` and the text `ba`, the counts are the same, but the order is wrong.

### Cost

The walk does constant work for each typed letter, and the name position only moves forward. That is O(n + m) time. It keeps two positions and no table, so it is O(1) space.
