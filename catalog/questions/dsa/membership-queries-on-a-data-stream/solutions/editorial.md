## Scan the list

A query can ask about any value, however long ago it arrived. So we can't throw an arrival away just because newer ones came.

The simplest way is to keep them all. `add` puts the value at the end of a list. `contains` reads the list from the front until it finds the value or runs out.

The picture below runs the fourth example, one call per step. Watch the brace: it covers the arrivals each query had to compare.

<figure data-figure="search-list"></figure>

Every answer is right, but look at the query that answered false. It had to read the whole list to be sure.

With n arrivals, a query takes O(n) time, and the list takes O(n) space. If about 50,000 values arrive and then about 50,000 queries all miss, that is about 2.5 billion comparisons.

## Hash set of arrivals

A query doesn't ask when a value arrived, or how many times. It asks for a yes or a no about one value.

So give each value its own yes or no. All start as no. An arrival turns its value to yes, and a query looks at its value and nothing else. **The value itself says where to look, so there is nothing to search.**

The picture below runs the same example this way. Watch the marker: each call looks at one value, whether the answer is true or false.

<figure data-figure="own-mark"></figure>

### Storing only what arrived

We can't really keep a mark for every value. From -10^9 to 10^9 there are about 2 billion of them, and at most 100,000 can arrive.

A hash set stores only the values that arrived, and still knows where to look. It works out a bucket number from the value, and keeps the value in that bucket. A bucket is a very short list.

The picture below uses five buckets, and picks one by the remainder after dividing by 5. Real hash sets use many more buckets and add new ones as they fill, so each stays short.

<figure data-figure="which-bucket"></figure>

The languages have this built in: `set` in Python, `unordered_set` in C++, `HashSet` in Java and `Set` in JavaScript. `add` inserts the value, and `contains` asks whether it is there.

### Why it's correct

A value enters the set at its first arrival and never leaves. So at any query, the set holds exactly the values that have arrived so far. A later arrival can't affect the answer, because it isn't in the set yet. A repeat finds its value already there and changes nothing.

It is tempting to keep only the latest arrival. The picture below runs that version on the same example. Watch what the last query asks about.

<figure data-figure="only-latest"></figure>

The answer should be true, because 8 did arrive. Newer arrivals never cancel older ones, so every different value must be kept.

### Cost

Each call works out one bucket and looks through a very short list. That is O(1) time on average, however long the stream gets.

The set keeps one entry for each different value. When all n arrivals are different, that is O(n) space. Repeats add nothing.
