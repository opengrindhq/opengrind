## Count pairs and merge the best one

Joining one pair changes the list, and a changed list has different pairs. So the joins can't all be planned from the text at the start. The second join may use a token that the first one made.

That tells us to work in rounds. Each round counts the pairs of the current list, chooses one, and writes a new list with that pair joined. Then the next round starts from the new list.

The picture below runs the rounds on `abcabc` with threshold 2. Watch the second round: the pair it joins doesn't exist in the starting list.

<figure data-figure="rounds"></figure>

### Counting the pairs

A round needs two facts about each pair: how often it occurs, and where it first starts. The first finds the most common pair. The second settles a tie. One pass over the list collects both, in two hash maps (tables that look up a value by its key) with the pair as the key.

The pass moves one place at a time, because the statement counts overlapping pairs. The picture below counts `aaab`. The middle `a` belongs to two pairs, and both count.

<figure data-figure="count-pairs"></figure>

Compare the threshold with the highest count, once the pass is over. A pair counted early may still grow, or be beaten by a later one.

### Writing the new list

Joining follows a different rule: replaced pairs never overlap. So this pass moves two places after a join, and one place after a copy.

It writes a separate list, because removing tokens from the middle of the old one would shift everything behind them each time. This rewriting step is usually called a merge.

<figure data-figure="join-pairs"></figure>

The pair was counted twice and joined once. That is what the statement asks for.

### Ties change the answer

A tie looks harmless, since both pairs may get joined in the end. But ids are handed out in the order of joining. On `bcbcabab`, both `bc` and `ab` occur twice, and `bc` starts first. The picture below shows a version that prefers the alphabet.

<figure data-figure="tie-by-letters"></figure>

It returns `[4, 4, 3, 3]`, but the answer is `[3, 3, 4, 4]`.

The first start must also come from the current list, not from the original text. The solution gets this right by building both maps afresh in every round.

### Why it always stops

A chosen pair occurs at least once, so every join makes the list shorter by at least one token. A text of `n` characters therefore has at most `n - 1` joins. With threshold 1, the joining goes on until a single token is left. That list has no pairs, so check for an empty map before taking the highest count.

### Cost

A round makes one pass to count and one to write, so it takes O(n) time. With at most `n - 1` rounds, the total is O(n²) time. For 5,000 characters, that is at most about 12.5 million pairs counted. The C++ version uses ordered maps, which add a factor of log n.

The two lists and the two maps never hold more than `n` entries each, so it is O(n) space.
