## Try every stretch

One forbidden string spoils every stretch that holds it. The strings have different lengths, and they can overlap. So it is hard to say at a glance where a valid stretch must stop.

The simplest way is to try each start. Walk right from it, one letter at a time, and look for every forbidden string inside the stretch. Stop when one appears. Every longer stretch from that start holds the same string, so none of them can be valid.

The picture below walks the first example. The grid has a cell for every stretch: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-stretch"></figure>

It is correct, because every stretch is either checked or known to hold a forbidden string. But it reads the same letters again from each start. And each check searches the whole stretch for all the forbidden strings.

With `n` letters, `m` forbidden strings and a longest string of `L` letters, that is O(n³ · m · L) time at worst. The stretch being checked takes O(n) space. A word of 100,000 letters is far too slow.

## Slide a left edge past each forbidden string

Turn the question round: for each **end**, where must a valid stretch start?

When the stretch takes in one more letter, its old letters were already valid together. So any new forbidden string inside it must end at the new letter. And no forbidden string is longer than `L`, which is at most 10. We cut the pieces of 1 to `L` letters that end here, and look each one up in a set.

The picture below does those lookups on the first example. Watch what a match tells us about the start.

<figure data-figure="lookups"></figure>

A matching piece that starts at `hit` rules out every stretch that starts at `hit` or earlier and reaches this letter. So `start` moves to `hit + 1`. If several strings end here, the one that starts last decides. Nothing ruled out can become valid later, because a longer stretch still holds the string.

This is a sliding window: both ends of the stretch only ever move right. The picture below runs it. Each step settles one column of the grid: one stretch is measured in blue, or green when it is a new longest. Shorter ones are grey, and the spoiled ones are crossed out.

<figure data-figure="slide"></figure>

### Why start never moves back

A long forbidden string can end after a short one and still start before it. By then `start` may already be past its first letter, so the string is not inside the stretch. Moving `start` back would let the short string in again. That is why the code keeps the larger value, `max(start, hit + 1)`.

The fourth example shows it. Watch the step where `lane` ends.

<figure data-figure="no-going-back"></figure>

### One letter past, not on it

The stretch must leave out the first letter of the forbidden string. If `start` lands on that letter, the whole string is still inside. On `word = "aab"` with `forbidden = ["aa"]`, that mistake returns 3, but the answer is 2.

### Cost

Each of the `n` letters needs at most `L` lookups, and cutting and looking up a piece reads up to `L` letters. Building the set reads all the forbidden strings once, `F` letters in total. So the time is O(n · L² + F). With `L` at most 10, it grows in step with the input.

The set takes O(F) space. The rest is a few numbers and one short piece.
