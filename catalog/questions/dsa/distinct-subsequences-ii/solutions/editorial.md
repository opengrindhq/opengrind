## Collect every string

A letter that comes back is the hard part. In `cdcd` you can spell `cd` in three ways, and it must count once.

The simplest way is to write down every string and let a set drop the repeats. Start with only the empty string. For each letter of `s`, put that letter on the end of every string so far, and keep the old strings too. A set holds each string once.

The picture below runs this on the second example. Watch the bottom row: the orange strings are ones we had already.

<figure data-figure="collect"></figure>

The set ends with 12 strings. One is the empty string, so the answer is 11.

This is correct, because every way to keep or delete letters is followed. But the set about doubles with each letter. With 26 different letters it already holds over 67 million strings, and `s` can have 2,000. Each string takes up to `n` letters to copy and store. So this is O(2^n · n) time and space. We need the size of the set without the strings.

## Count by last letter

Without repeats, each letter would double the set, and doubling is easy. So we need to know how many strings are repeats, and which ones.

Look at the orange strings again. When the second `c` arrived, the repeat was `c`. When the second `d` arrived, the repeats were `cd` and `d`. They are exactly the old strings that end in the letter being added.

So sort the strings by their last letter. The picture below is the same run, with one row for the strings each letter makes. Watch what happens to the old row when its letter comes back.

<figure data-figure="last-letters"></figure>

The new row holds everything the old row held. So the old row can be thrown away, and nothing is lost or counted twice.

That means we never need the strings, only how many are in each row. Keep one count for each of the 26 letters. When a letter arrives, add up all the counts, plus one for the empty string. That total is the letter's new count, and it replaces the old one.

<figure data-figure="counts"></figure>

Each count was worked out from the row above it. A method that builds each answer from smaller answers it has saved is called dynamic programming.

### Why nothing is missed or counted twice

Take any string that ends in `c`. Remove that `c`, and what is left could be spelled before the latest `c` arrived. So the total covers every string that ends in `c`, and each one comes from a different shorter string.

Two strings with different last letters can't be equal. So the final sum over the letters counts each string once.

The near-miss is adding the total to the old count. On `mm` that gives 1, then 1 + 2 = 3. But only `m` and `mm` can be spelled, so the answer is 2.

The other slip is leaving out the one for the empty string. Then every count stays at 0, because a letter on its own is never counted.

### Cost

Each letter needs one sum of 26 counts, which is constant work. So this is O(n) time. Only the 26 counts are stored, so it is O(1) space.

Counts grow very fast, so take each new total modulo `10^9 + 7`. The final sum needs it once more. Only additions are used, so this never changes the result.
