## Try every length from the longest

We know neither how long the piece is nor where its two copies start. The copies may even share letters.

The simplest way is to try every length, longest first. A copy can't be the whole string, so begin one letter short of it. Cut out every piece of that length and put each in a set. A piece the set already holds appears twice, so return it. If the length has no repeat, try one letter less with an empty set.

The picture below runs this on `banana`. Watch the rows fill until a piece is met twice.

<figure data-figure="every-length"></figure>

It is correct, because every longer length was checked first. But there are about n lengths with up to n pieces each, and cutting a piece costs its length. That is O(n³) time. The set can hold n pieces of about n letters, so space is O(n²). For 30,000 letters that is far too slow.

## Sort the suffixes

Comparing pieces of one length at a time throws work away. Look at where the copies start instead. The text from a position to the end of the string is a suffix. If a piece appears twice, two suffixes begin with it.

So the question becomes: which two suffixes share the longest front? Put them in dictionary order. All the suffixes that begin with the same piece now stand together, in one block. So some two neighbours in that block share the whole piece.

In the picture below, each step measures one row against the row above. The grid beside it crosses out every pair this makes needless.

<figure data-figure="neighbours"></figure>

The sorted list of suffix starts is called a suffix array.

### Why neighbours are enough

Take two rows further apart that share a front. The rows are in dictionary order, so every row between them begins with that front too. The lower row and its neighbour share at least as much. So a far pair never beats a neighbouring one.

Neighbours in the list are not neighbours in the string. On `abcxyzabc`, comparing each position with the next finds nothing, but `abc` appears twice.

### Sort without comparing whole suffixes

Comparing two suffixes letter by letter can take n steps. Instead, sort in rounds. The first round compares two letters, the next four, then eight.

A round needs only two numbers for each suffix. The front is its own rank from the last round. The back is the rank of the suffix that starts where the front's letters end. Stop when every rank is different. The picture below needs two rounds.

<figure data-figure="rounds"></figure>

### Measure without starting over

Counting each neighbouring pair from its first letter can also take too long. Go through the starts from left to right instead, and carry the count along.

Say a suffix shares h letters with the row above it. Drop the first letter of both. The next suffix then shares h − 1 letters with some suffix above it. So it shares at least that many with the row just above, and those letters need no second look. This is Kasai's method.

<figure data-figure="carry"></figure>

### Cost

Each round doubles the letters compared, so there are about log n rounds. Each round sorts n suffixes, which takes O(n log n) time. That makes O(n log² n) in all. The count drops by at most one at each start, so the measuring reads O(n) letters. The ranks, order and counts take O(n) space.

A different way also passes. If a piece of some length repeats, so does a shorter one, so you can binary search the length. A rolling hash, a number updated as the window slides, then stands for each piece. Two different pieces can share a hash, so compare the letters before trusting a match.
