## Try every piece from every position

From any position, several pieces may fit. We can't tell yet which one leaves a tail that can be finished.

Taking the longest piece looks natural, but it fails. The picture below tries it on the second example.

<figure data-figure="longest-first"></figure>

So we need every place a piece could end. For each position, keep `best`: the fewest pieces that spell the target up to there. Then go through the target from left to right.

At each start that some pieces already get to, compare the target with every word, letter by letter. The longest match is the longest valid piece. Every shorter piece from that start is a beginning of the same word, so it is valid too. Each end up to there is offered one more piece than its start took.

In the picture below, each cell is one piece. Its row is the start and its column is the end. Watch position 5: it gets its count from start 2, which falls inside "abcd", the longest piece from position 0.

<figure data-figure="every-piece"></figure>

A start's count is final before we use it, because every piece into it starts further left. So no cheaper way is missed.

Comparing one start with every word can cost the total length of the words, `S`. With `n` letters in the target, that is O(n × S) time. It is worst when all the letters are the same. The counts take O(n) space.

## Longest piece per position, then a heap

Two things are slow: finding the longest piece from a start, and offering a count to every end it covers.

### Find the longest piece faster

If a piece is valid, every shorter piece from the same start is valid. If it isn't, no longer one can be, because the longer one starts with it. So one test in the middle settles half of the lengths left. That is a binary search on the length.

The picture below finds the longest piece from each start. Green pieces are valid, and crossed ones are not.

<figure data-figure="find-reach"></figure>

Each test must be quick, whatever the length. So turn strings into numbers, called hashes, that act as fingerprints. Put the hash of every beginning of every word in a set.

A rolling hash gives the hash of any stretch of the target from two stored values. Then one look-up says whether that stretch is valid. Two different strings could share a hash, so the code joins two hashes. That makes a false match extremely unlikely.

### Find the fewest pieces faster

Don't write a count to every end. Let each start's longest piece wait, and work out one end at a time.

A waiting piece can be cut short to end at the current position, as long as it reaches that far. Of those that do, we want the one with the fewest pieces before it. A min-heap, a structure that keeps its smallest item at the front, gives us that one.

If the front piece ends too early, drop it. Later positions are further away, so it can never help again. The picture below shows this at position 5.

<figure data-figure="sweep"></figure>

If nothing is waiting, no piece gets to this position. It stays at `-1`, and no piece is allowed to start there.

Forgetting to drop ended pieces breaks the second example. The piece "abcd" would still be at the front for position 5, and the answer would be 1, not 2.

### Cost

Hashing the words takes O(S) time. Each of the `n` starts needs a binary search, O(log n) look-ups. Each start also enters and leaves the heap at most once, O(log n) each. That is O(n log n + S) time. The hashes, counts and heap take O(n + S) space.
