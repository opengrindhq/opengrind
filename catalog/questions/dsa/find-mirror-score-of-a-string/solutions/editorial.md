## Walk back from each letter

Each letter wants the nearest unmarked mirror to its left. We don't know how far away that is, or whether there is one.

The simplest way is to do what the question says. From index `i`, walk left one index at a time. Skip an index that is marked, and one that holds any other letter. The first unmarked mirror we meet is the nearest, so mark both and add the distance.

The picture below runs this on the fourth example, `aabzyzz`. Watch the grid: each line fills with the indices that one letter looked at.

<figure data-figure="look-back"></figure>

It is correct, but it looks at the same indices again and again. The last `z` walks over all six letters before it and finds nothing. In the worst case every letter walks back to the start, so 100,000 letters take about 5 billion looks. That is O(n²) time. The marks take O(n) space.

## Pair with the newest waiting mirror

The walk wastes its time on marked indices and on other letters. So keep only what it is searching for: for each letter, a list of the indices that are still unmarked. We call those indices waiting.

We read from left to right, so each new index joins the right end of its letter's list. Every list is therefore in order, and its last index is the nearest one. The partner is always at the end of the mirror's list, and no search is needed.

At each letter, look at its mirror's list:

- If the list has an index, take the last one off and add the distance. Both are now marked, so neither is on any list.
- If it is empty, add the current index to the end of this letter's own list.

The picture below runs the same example. Watch the two `a` indices: the first `z` takes 1, and a later `z` takes 0.

<figure data-figure="waiting"></figure>

A list where the newest item is the first to leave is called a stack. Here there is one stack for each letter.

### Why it is always the nearest

The mirror's list holds every unmarked index with that letter, and nothing else. An index joins when it is left unmarked, and it leaves when it is marked. Taking the last one doesn't disturb the order of the others, so the next letter can trust the end of the list too.

Taking the first index would give the farthest partner. On `aaz` that mistake scores 2, but the answer is 1.

One shared list for all letters fails too. On `cbaxyz` the `x` needs the `c`, but the last index on a shared list would be the `a`. Each letter needs its own list so that other letters never stand in the way.

### Cost

Each index joins a list at most once and leaves at most once, so this is O(n) time. The lists together hold at most `n` indices, which is O(n) space.

The score can be larger than it looks. With 50,000 `a`s followed by 50,000 `z`s, it is 2,500,000,000. That doesn't fit in a signed 32-bit integer, so the total needs 64 bits in C++ and Java.
