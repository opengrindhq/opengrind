## Keep every key in one list

A set must answer one question again and again: is this key here? `add` asks it too, so that no key is stored twice. `remove` asks it before it takes anything out.

The simplest set keeps its keys in one list and searches that list on every call.

The picture below runs the fourth example, one call per step. Watch the brace: it marks the keys a call had to compare.

<figure data-figure="scan"></figure>

It is always right. But a key that isn't there is compared with every key that is. With 6,000 keys stored, one such call makes 6,000 comparisons. That is O(n) time per call for n stored keys, and O(n) space.

## Let the key choose its bucket

The list is slow because a key could be anywhere in it. So decide where each key must go, using nothing but the key itself.

Make 1,000 small lists, called buckets, numbered 0 to 999. A key goes into the bucket numbered `key mod 1000`, its remainder when divided by 1,000. The same key always gives the same remainder. So if a key is stored at all, it is in that one bucket, and no other bucket needs a look.

The picture below builds the same example up to `contains(2002)`. Only the buckets these calls open are drawn. Watch how each call's remainder names the one bucket it opens.

<figure data-figure="one-bucket"></figure>

The list compared 2002 with all four keys. Here it meets only the two in bucket 2.

The next picture makes the last four calls. Watch 1002 leave bucket 2 without disturbing the key beside it.

<figure data-figure="take-out"></figure>

A rule that turns a key into a bucket number is a hash function. Two keys landing in one bucket is a collision, and keeping a list in each bucket to hold them is called separate chaining.

### Why it is correct

Every call for a key goes to the same bucket, so `remove` and `contains` look exactly where `add` put it. Inside the bucket, keys are compared whole. So 1002 and 2 share a bucket but are never mistaken for each other.

Each key is also stored at most once, because `add` looks before it adds. Without that look, adding 4 twice stores two copies. One `remove(4)` then leaves a copy behind, and `contains(4)` wrongly says true. The test `dup-add-remove` catches this.

The search must also reach the end of the bucket. A `remove` that stops one key early never takes out the last one, and `remove-last-in-group` catches it.

### Cost

Finding the bucket is one division. Then a call searches that bucket. When keys are spread evenly, 10,000 keys leave about 10 in each bucket, so a call is O(1) on average at these limits. If every key had the same remainder, all of them would sit in one bucket, and a call would be O(n) again.

The space is O(n + 1000): the n keys, and the 1,000 buckets even when they are empty.

### One flag for every possible key

Keys here only go up to 1,000,000. So an array of 1,000,001 true-or-false flags also works, with one step per call and no collisions. Its size depends on the largest possible key, not on how many keys are stored. If a key could be any 64-bit number, it would never fit in memory, and buckets still would.
