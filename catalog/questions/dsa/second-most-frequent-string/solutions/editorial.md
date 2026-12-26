## Count once, then rank the words

A word's copies can be anywhere in the list. We can't say which word is second until the last one is read.

The direct way takes one distinct word at a time and reads the whole list to count its copies. Then it picks the second highest count. With `n` words, `k` of them distinct, that is `k` full reads, or O(k × n) time.

Each of those reads passes over every word and uses only the copies of one. A single read can count them all, if it keeps a separate count for each distinct word.

The picture below does that on the test `first-seen-trap`. Watch second place: it goes from `zed` to `xu` on the way.

<figure data-figure="count"></figure>

Keeping a count you can look up by its word is the job of a hash map.

The counts are right, but the rows aren't in a useful order yet. So we rank the distinct words: put them in order, highest count first. The next picture compares the second row before and after.

<figure data-figure="rank"></figure>

### Why it is correct

Every copy adds one to its own word's count, so the final counts are exact. No two counts are equal, so the ranking has no ties. Exactly one word stands above the second one, which is what "second most frequent" means.

A list with one distinct word has no second place. Check the number of distinct words, not the length of the list. The test `repeats-one-word` holds six words, but only one distinct word, so the answer is an empty string.

Count each word exactly as it is given. In `case-matters`, changing everything to lowercase merges `Apple` with `apple`, and the answer is lost.

### Rank from the right end

A sort usually puts the lowest value first. Taking the second word of that order is a quiet mistake. With three distinct words the middle one is second from both ends, so the first example still passes. The second example, `x, y, y`, shows the difference.

<figure data-figure="wrong-end"></figure>

### Cost

Counting takes O(n) time, taking the lookup of one word as one step. Ranking `k` distinct words takes O(k log k).

Here `k` is small, because all the counts are different. The smallest possible counts are 1, 2, 3 and so on. For 44 distinct words those already add up to 990, and 45 would need 1,035. So a list of 1,000 words has at most 44 distinct ones. The ranking is small next to the counting, and the total is O(n) time.

That limit also keeps the direct way at 44 reads or fewer, so it would pass here too. One read still saves up to 43 of them.

The counts and the ranked words take O(k) space. That is never more than O(n).
