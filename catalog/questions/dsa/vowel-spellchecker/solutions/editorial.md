## Scan every word for each query

A query can fit several words, under different rules. The answer depends on which rule goes first, and then on which word comes first in the list.

The simplest way is to do just what the rules say. For one query, read the list looking for the same text. If that finds nothing, read it again ignoring case. If that finds nothing either, read it a third time and let any vowel stand for any other. Each pass stops at the first word that fits.

The picture below answers the four queries of the first example. Watch how much of the grid turns blue. A query that fits nothing compares itself with every word, three times.

<figure data-figure="scan"></figure>

It is correct, because the passes follow the rules one by one. But with 5,000 queries and 5,000 words, three passes make 75 million comparisons.

For `Q` queries, `W` words and words of up to `L` letters, that is O(Q × W × L) time. Besides the answers, it needs only O(L) space for the texts being compared.

## Lookup tables for each rule

Each comparison asks whether two words are the same once some difference is ignored. So remove the difference first. Then plain equality is enough.

- To ignore case, write the word in lower case. `Hat` and `HAT` both become `hat`.
- To ignore vowels too, also turn each vowel into a star. `hat`, `hot` and `hut` all become `h*t`.

Two words fit a rule exactly when they become the same text. That text is a key, something to store a word under and find it by. So we read the list once and build a hash map for each of these two rules. A hash map finds the entry for a key in one step on average, however many it holds.

The picture below stores the words of the first example. Watch `Hat` and `hat`: when a key is already taken, the earlier word stays.

<figure data-figure="build"></figure>

The first rule needs no key of its own. A hash set of the words as written tells us whether the query is there.

Now a query makes its own keys and looks them up, in the order of the rules. The picture below answers the same four queries. A crossed-out text was not found.

<figure data-figure="answer"></figure>

### Why it picks the right word

Every word that fits a rule shares the query's key for that rule, and no other word does. The table keeps only the first word for each key, so one lookup gives the first word that fits. The lookups go in the order of the rules, so a later rule answers only when the earlier ones found nothing.

A star keeps the vowel's place. If we deleted the vowels instead, `bn` would match `bin`, though their lengths differ.

### The near miss

Every word that fits the any-case rule also fits the vowel rule. So it is tempting to ask the vowel table first. But that table may hold an earlier word that fits only by its vowels. The picture below shows it on the list `hot`, `hat`.

<figure data-figure="wrong-order"></figure>

### Cost

Making the keys reads each letter of a word or a query a fixed number of times. A lookup also reads the letters of its key. So the time is O((W + Q) × L) on average. The set and the tables hold at most one entry for each word, which takes O(W × L) space.
