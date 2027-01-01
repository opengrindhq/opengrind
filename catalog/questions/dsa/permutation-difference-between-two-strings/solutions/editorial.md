## Search t for each letter

Walking `s` tells us where each letter sits in `s`. It doesn't tell us where that letter sits in `t`, and the gap needs both.

The simplest way is to go and look. For each letter of `s`, read `t` from the left until the letter turns up. Take the distance between the two positions and add it to the total.

The picture below runs this on the fourth example, `s = "plane"` and `t = "panel"`. Each row of the grid is one search. A cross is a letter that didn't match, and green is the match.

<figure data-figure="search"></figure>

It is correct, because every letter of `s` is somewhere in `t`. But each search starts again at the left. Finding five letters took 15 looks at a string of length 5.

A string of `n` letters takes `1 + 2 + ... + n` looks, since each position of `t` is found exactly once. That is O(n²) time. It needs only O(1) space. With at most 26 letters this is 351 looks, so it passes. The repeated reading is still waste we can remove.

## Store positions in t, then walk s

Every search asks the same kind of question: where is this letter in `t`? No letter repeats, so each question has exactly one answer, and that answer never changes. We can write all the answers down before anyone asks.

So read `t` once. For each letter, store its position in a table. A table that finds a value by its key, here a position by its letter, is called a hash map.

<figure data-figure="write-down"></figure>

Now walk `s`. For each letter, look up its position in `t`, take the distance, and add it to the total.

In the next picture, each letter stands at its position in `s`. Every place it has to move becomes one tinted cell. Watch the tinted cells grow with the total.

<figure data-figure="add-gaps"></figure>

### Why it is correct

Each letter is visited once in `s`, and its table entry is its only position in `t`. So each gap is added exactly once, and nothing else is added.

Two near misses are easy to write:

- **Leaving out the absolute value.** A move right then counts as negative and a move left as positive. Both strings use the same positions, so these always cancel to 0. On `s = "ab"`, `t = "ba"` that returns 0, but the answer is 2.
- **Counting the letters that moved.** On `s = "xyz"`, `t = "zxy"` all three letters move, which gives 3. But z moves two places, so the answer is 4.

### Cost

We read `t` once and `s` once, and each lookup takes constant time on average. That is O(n) time. The table holds one entry per letter, so it is O(n) space.

Only 26 letters are possible, so the C++ and Java versions use an array of 26 positions, one slot per letter. Its size never changes, however long the strings are.
