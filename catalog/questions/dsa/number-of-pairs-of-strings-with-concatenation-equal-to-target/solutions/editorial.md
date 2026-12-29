## Join every pair

A word may be the first half of one pair and the second half of another. Texts repeat too, so we count positions, not texts.

The simplest way is to join every ordered pair of different positions and compare the result with `target`.

The picture below runs this on the third example. The grid has a cell for every ordered pair: the row's word comes first, then the column's. Watch the dots on the diagonal. The first `2` followed by itself would spell `22`, but that is one position used twice.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But `n` words make `n × (n - 1)` pairs, and each join costs up to `L` digits, where `L` is the length of the longest text. That is O(n² × L) time and O(L) space. Most of the work is joining words that never had a chance.

## Count the matching second halves

Pick the first half, and the second half is no longer a choice. If `91` starts `919`, only the text `9` can finish it. If the word doesn't start the target, nothing can finish it.

The picture below tries each word of the first example as the first half. Blue is what the word covers, and green is what is left.

<figure data-figure="forced-half"></figure>

So one question remains for each word: how many positions hold exactly the text that is left? Scanning the list for it would bring back the slow version. Instead, we count every text once, before we start. The counts go in a hash map from each text to how often it appears, which answers with one lookup.

The next picture runs on the fourth example, where texts repeat. Watch the grid: one lookup settles a whole row, instead of one join for every cell. The current row is blue.

<figure data-figure="row-lookup"></figure>

### Why the count is right

Each pair has one first half, so it is counted in exactly one row, the row of its first position. In that row, the second half must equal the rest exactly. The table's count is the number of positions where it does.

One case needs care. When the rest equals the word, the count includes the word's own position, the red cell. That is not a pair, so we take one away. We take away only one: the other copies are real partners.

Forgetting this breaks on `nums = ["3", "4"]` with target `33`. The rest is `3`, the table holds it once, and the code reports 1. The answer is 0, because there is only one `3`.

### Cost

Let `T` be the length of the target. Counting the texts reads each word once, up to `L` digits each. After that, each word costs one comparison with the start of the target, one cut and one lookup. What is left can be almost as long as the target, so cutting it and looking it up reads up to `T` digits. With `n` words, that is O(n × (L + T)) time. The table holds up to `n` texts and we keep one cut at a time, so it takes O(n × L + T) space.
