## Census of subsequences

We want the longest string that only one entry can make. But an entry of 10 letters can make about a thousand strings, and there may be 50 entries.

The simplest way is to write them all down. Every letter of an entry is either kept or deleted. So go through every choice, and collect the different strings the entry makes. Then add one to the count of each. At the end, a string with a count of one is uncommon, and we want the longest of those.

The picture below counts for `dog`, `cat` and `bird`. Watch the letter `d`, and which string wins.

<figure data-figure="every-string"></figure>

Nothing is skipped, so the answer is right. But one more letter doubles the number of strings. An entry of `L` letters gives `2^L` choices, and each takes up to `L` steps to build. For `n` entries that is O(n · 2^L · L) time. Storing the strings takes O(n · 2^L · L) space. At 10 letters this still runs in time. At 30 it would not.

## Pairwise check

The winner was `bird`, a whole entry. That was no accident.

Suppose some entry can make another. Then it can also make every string that other entry makes. The picture below shows it with `gate` and `ate`.

<figure data-figure="whole-entry"></figure>

Now take an entry that makes an uncommon string. No other entry can make that entry, or it would make the string too. So the whole entry is uncommon, and at least as long as the string.

The longest uncommon string is therefore always as long as some whole entry. We need to test only `n` strings, not `n · 2^L` of them.

### Can one entry make another?

Read the other entry from the front, looking for the letters we need in order. Take each one when it turns up, and pass over the rest. The picture below tests `aba` and `bab` against each other.

<figure data-figure="letter-by-letter"></figure>

If every letter is found, the other entry can make this one. This is usually called a subsequence test.

### Test every entry

An entry that no other entry can make is uncommon. Keep the longest length among those. If there are none, the answer stays at `-1`.

<figure data-figure="keep-longest"></figure>

### Near misses

**Equal entries rule each other out.** Entries count by position. So skip only the entry's own position, never every equal entry.

**Appearing once is not enough.** In the picture below, `ate` appears once, and yet the answer is -1. The test `duplicate-hides` catches a solution that only counts copies.

<figure data-figure="ruled-out"></figure>

**Letters may be skipped.** A test for one unbroken piece misses that. The next picture runs that mistake on `gap-not-substring`.

<figure data-figure="one-piece"></figure>

### Cost

There are fewer than `n²` pairs to test, and each test reads at most `L` letters. That is O(n² · L) time: about 25,000 letters at these limits. The census builds about 50,000 strings instead, with up to half a million letters. Beyond a few variables nothing is stored, so it is O(1) space.
