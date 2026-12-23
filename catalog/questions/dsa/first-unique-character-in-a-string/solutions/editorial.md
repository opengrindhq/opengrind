## Count each letter again

When you read a letter, you can't tell yet if it is unique. Its copy may be at the far end of the string.

The simplest way is to go and look. Take the positions from the front. For each one, read the whole string and count its letter. Return the first position whose count is 1. If there is none, return -1.

The picture below runs this on the fourth example, `abacbd`. Blue marks every copy of the letter being counted.

<figure data-figure="count-again"></figure>

It is correct, because each count is exactly what the question asks about. But every position tried reads all of `s`. With 100,000 letters that can be 10 billion reads. That is O(n²) time and O(1) space.

Look at the two positions that hold `a`. Both got a count of 2, and the second count taught us nothing new.

## One count table, then one scan

A letter's count doesn't depend on where you stand. So count every letter once, before choosing anything.

There are only 26 letters, so a list of 26 counts holds them all. Each letter has its own slot: its place in the alphabet, `a` first and `z` last.

1. Read `s` once. For each letter, add 1 to its count.
2. Read `s` again from the front. Return the first position whose letter has a count of 1.
3. If the second pass reaches the end, return -1.

The picture below runs both passes on the same string. Watch the blue counts in the first pass. Two of them turn orange when a second copy arrives, so choosing early would have been wrong.

<figure data-figure="count-then-look"></figure>

The second pass never searches for a copy. One look at a count settles each position.

When every letter repeats, the second pass finds nothing to return. The picture below shows that pass on the third example.

<figure data-figure="none-left"></figure>

### Why it is correct

After the first pass, a count of 1 means the letter is at this position and nowhere else. The second pass goes from the front and stops at the first such position. Every position before it was ruled out, so none can be earlier.

### The traps

- **Checking only the neighbours.** In `abca`, the first `a` has no `a` beside it. But there is another at the end, so the answer is 1, not 0.
- **Not stopping.** In `aabbcd`, both `c` and `d` are unique. A scan that keeps going and overwrites its answer ends on `d`, at position 5. The answer is 4.
- **Scanning the counts instead of the string.** The counts are in alphabet order. The first count of 1 is the unique letter nearest to `a`, which may not come first in `s`.

### Cost

Each pass reads every letter at most once, so the time is O(n). The counts take 26 slots however long the string is, so the space is O(1). Keeping one count for each kind of item is called frequency counting.
