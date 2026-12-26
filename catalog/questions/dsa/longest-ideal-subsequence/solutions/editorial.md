## Compare with every earlier letter

Each letter you keep limits the next one, and you can't yet see which letters are coming.

The tempting plan is to keep every letter that fits the last one kept. The picture below runs it on the fourth example, `s = "gbdcbaf"` with `k = 2`. Watch the crosses: once `g` is kept, five letters in a row can't join.

<figure data-figure="greedy"></figure>

It keeps 2 letters, but dropping the `g` gives `bdcba`, which has 5. So we can't commit to one string as we go.

Instead, notice that every ideal string ends at some letter. For each position `i`, work out the longest ideal string that ends exactly there, and call it `best[i]`. Alone, a letter is a string of 1. Otherwise some earlier letter within `k` places comes just before it. So `best[i]` is one more than the largest `best[j]` among those earlier letters.

Watch the green cells below: they are the earlier letters close enough to come before the purple one.

<figure data-figure="ending-here"></figure>

The answer is the largest `best`, wherever it sits. Here it is under the `a`, not under the last letter.

### Cost

Each letter looks at every letter before it. For 100,000 letters that is about 5 billion pairs, or O(n²) time. The space is O(n), for `best`. That is too slow.

## Best length ending at each letter

Look at the two `b`s in the example. The first ends a string of 1, the second a string of 4. Any letter that can follow the first string can also follow the second, since both end in `b`. So the shorter one is never needed again.

**Only the last letter decides what can come next, so one number per letter is enough:** the longest ideal string so far that ends with it. That is 26 numbers, however long `s` is.

When a letter arrives, look at the numbers for the letters from `k` places below it to `k` places above it. Take the largest, add one, and store it for this letter. If they are all 0, the letter starts a string of its own.

In the picture below, watch the green cells. They are the only numbers a step reads. When the second `b` arrives, its 4 replaces the old 1.

<figure data-figure="per-letter"></figure>

Keeping a best answer for each smaller question, and building the next from those, is called dynamic programming.

### Why nothing is missed

Take any ideal string that ends with the letter just read. The letter before it is within `k` places, so its number is one of those we look at. That number is at least as long as the string without its last letter. So the new number is never too short. It is never too long either, because each number counts a real string.

### The traps

- **Leaving out the letter itself.** A letter is 0 places from its own copy, so it can follow it. Skip that cell and `mmmmm` with `k = 3` gives 1, not 5.
- **Refusing a gap of exactly `k`.** On `eg` with `k = 2` that gives 1, but the answer is 2.
- **Running off the alphabet.** Near `a` or `z`, cut the range at the ends. In Python a negative start counts from the end of the list, so the range misses the cells you want.
- **Returning the last number stored.** In the example that is 3, for `f`. The answer is the largest of all, 5.

### Cost

Each letter looks at no more than 26 numbers, so the time is O(26·n), which grows in step with `n`. The space is 26 numbers, whatever the length of `s`.
