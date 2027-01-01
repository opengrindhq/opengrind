## Write out the keys first

Counting places where the letter changes is easy. The hard part is that the string shows characters, and the question asks about keys. `x` and `X` are two characters on one key.

So first turn each letter into the name of its key. We can use the lowercase letter as the name: `x` and `X` both become `x`. Write these names in a second row.

Now a switch is simply two different neighbours in that row. Start at the second key, compare each key with the one before it, and count the pairs that differ.

The picture below does this on the first example, `xXyYzz`. The keys row is already written at the start. Watch the count under it: it grows only where the key changes.

<figure data-figure="key-row"></figure>

This is correct and already fast. Writing the row and counting on it are two passes, so the time is O(n). But the row holds a key for every letter, so the space is O(n).

## Compare neighbours ignoring case

A switch depends on two neighbours and nothing else. So we never need the whole row, only two keys at a time.

At each position `i`, from 1 on, work out two keys: `before`, for the letter at `i - 1`, and `key`, for the letter at `i`. If they differ, add one to `changes`. Then move on and forget them. Reading the string once like this is called a single pass.

The picture below reads the same string. The two boxes under it are all the keys we hold.

<figure data-figure="two-keys"></figure>

### Why it is correct

Every letter after the first is compared once with the letter just before it. That is exactly how the question defines a switch. Two letters share a key only when their lowercase forms are equal, so the comparison is right for every pair.

The first letter has nothing before it. The loop starts at position 1, so that letter is never counted.

### The traps

**Comparing the letters as typed.** `x` and `X` are different characters, so a plain comparison calls them a switch. The picture below does this on `xXyY` and returns 3. The right answer is 1.

<figure data-figure="case-kept"></figure>

**Counting different keys.** The number of different letters is not the number of switches, because the user can come back to a key. `xyxyxy` uses two keys but has 5 switches.

**Counting the first letter.** Pressing the first key is not a switch. For `q`, the answer is 0.

### Cost

There are `n - 1` pairs, and each takes constant work, so the time is O(n). We keep two keys and one count, so the space is O(1).
