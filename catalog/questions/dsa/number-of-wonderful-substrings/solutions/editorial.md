## Check every substring

One more letter can spoil a wonderful substring, and the next can repair it. So we can't stop early at a substring that fails.

The simplest way is to check them all. Fix a start, then take in one letter at a time. We don't need the counts themselves, only whether each is odd or even. Taking in a letter flips that letter from even to odd, or back.

The picture below runs this on `abbc`. The grid has a cell for every substring. Watch the first row: `ab` fails, then the second `b` makes `abb` count.

<figure data-figure="every-substring"></figure>

The code keeps ten yes-or-no flags in one number, one bit for each letter. A bit is 1 when its letter is odd. Subtracting 1 and taking the AND removes the lowest 1. If nothing is left, at most one letter was odd.

This is correct, because no substring is skipped. But 100,000 letters have about 5 billion substrings. That is O(n²) time and O(1) space, which is too slow.

## Count pairs of running flags

Read the word once from the front, and keep the set of letters that are odd so far. On `abbc` it ends as `a` and `c`.

Now take the substring `bbc`. Before it comes only `a`. The picture below takes that front away.

<figure data-figure="front-cancels"></figure>

Odd minus odd is even, and so is even minus even. So a letter is odd in the substring only when it switched between odd and even since the front. The substring's odd letters are the ones where the two sets differ.

That gives the rule. A substring ending here is wonderful when the set before it differs from the set now in at most one letter:

- **The same set:** no letter is odd in between.
- **One letter apart:** exactly that letter is odd.

With ten letters, that is one set plus ten flips. We don't need to know where those earlier sets were, only how many times each came up. So keep a table of counts.

For each letter, flip its bit. Look up the same set and the ten flips, and add those counts to the answer. Then count the current set in the table.

In the picture below, the left grid keeps the odd letters after each front, in orange. A row of the right grid holds the substrings that start after that front. Compare the blue row, the set now, with each row above it: one difference or none turns the cell green.

<figure data-figure="running-flags"></figure>

Watch the third letter. The set `a` came up before, so `bb` counts with no odd letter. Two more sets are one letter apart, for `b` and `abb`. In the table, blue is the same set and pink the ones a letter apart. It shows only sets of `a`, `b` and `c`. The code also flips `d` to `j`, but those sets never came up here.

A set of flags stored in one number is called a bitmask. The flags of a front are a prefix XOR, because XOR is the operation that flips a bit.

### Why nothing is missed

Every substring has one end and one front before it. When we reach that end, the front's set is already in the table. The table starts with the empty set counted once, for substrings that start at the first letter. Leave it out, and the word `a` returns 0 instead of 1.

All ten letters need a flip. Stop at the ninth, and `jaj` returns 2, not 4: the two substrings `j` are missed.

Look up first, then count the current set. The other order pairs each position with itself, which counts an empty substring.

### Cost

Each letter costs 11 lookups, so this is O(10 · n) time. The table, an array or a hash map, holds at most one count for each of the 2¹⁰ = 1,024 sets. That is O(2¹⁰) space, however long the word is. A word of 100,000 equal letters gives 5,000,050,000, so the total needs 64 bits.
