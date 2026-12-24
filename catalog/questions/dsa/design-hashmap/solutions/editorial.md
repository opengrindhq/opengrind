## Keep a list of pairs and scan it

Every call names a key, and the hard part is finding where that key's value sits. The simplest answer is to look everywhere.

Keep each pair as a `[key, value]` entry in one list. Every call reads the list from the front until it meets its key. `get` returns the value there, `put` changes it, and `remove` takes the pair out.

The picture below runs the fourth example. Watch the brace: it covers the pairs each call had to read.

<figure data-figure="scan"></figure>

A new key costs a full read too. `put` must be sure the key is not stored, or one key could end up with two pairs. A missing key is the same: only the end of the list proves it.

It is correct, and at these limits it finishes. But a call takes O(n) time for n stored pairs, so thousands of pairs can mean thousands of reads for one `get`. The space is O(n).

## Hash the key into buckets

Most of those reads are of pairs the key could never be in. So let the key itself say where to look.

Split the pairs over 1,000 short lists, called buckets. Divide the key by 1,000, and the remainder is the number of its bucket. Key 1007 leaves 7, so it goes in bucket 7. The same key always leaves the same remainder, so every later call looks in the same bucket.

A rule that turns a key into a place like this is called a hash function. Two keys can land in one bucket: 7 and 1007 both do. That is a collision, and it is harmless here, because each pair keeps its own key. Keeping the colliding pairs in a list is called separate chaining.

The picture below runs the same calls. The last column lists the bucket each call opened, so a number that comes back is a bucket opened again.

<figure data-figure="one-bucket"></figure>

### Why it's correct

A key can only be in the bucket its remainder names. When that bucket doesn't hold it, no other bucket can. Inside the bucket, compare whole keys, not remainders, or `get(1007)` could return the value of key 7. The test `same-bucket-keys` checks this.

### Cost

With keys spread out, a bucket holds about n / 1000 pairs. That is ten at most here, so a call is close to constant time. If every key left the same remainder, one bucket would hold them all, and a call would take O(n). The space is O(1000 + n), for the buckets and the pairs.

## Use one slot for every key

Collisions happen because there are more keys than buckets. But these keys are small: 0 to 1,000,000. We can afford a place for each one, and then the key is the index and there is nothing to search.

Make an array of 1,000,001 slots, with `-1` in every one. `put` writes the value at index `key`. `get` reads that slot. `remove` writes `-1` back.

The picture below follows the four slots the fourth example uses. Read up the shaded column from a `get`, and the first number you meet is the answer.

<figure data-figure="slots"></figure>

### Why it's correct

Each slot belongs to one key, so it always holds the last thing written for that key. Values are never negative, so `-1` can't be mistaken for one.

Two slips break it. Treating 0 as empty fails `overwrite-with-zero`, where 0 is the stored value. Making 1,000,000 slots leaves none for key 1,000,000, which `limits-both-ends` uses.

### Cost

Each call touches one slot, so it takes O(1) time. The price is memory: 1,000,001 slots for every map, even an empty one, and O(10^6) time to fill them once. With keys up to a billion that would be too much, and the buckets would be the right choice.
