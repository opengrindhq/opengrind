## Scan the banned list for each word

Take each word in the message and search the banned list from start to end. Count the matches, and stop as soon as there are two. This is correct. It is just too slow here: with 100,000 words in each list, the searches can add up to 10 billion comparisons. Time O(n × m), where n is the message length and m the banned list length. Space O(1).

## Put the banned words in a hash set

Build a hash set from `banned_words` once. After that, each word in the message takes constant time to check. Count the hits, and return `true` the moment the count reaches two.

On the first example, `message = ["buy", "cheap", "offer", "now"]` and `banned_words = ["cheap", "offer", "sale"]`:

- The set is {cheap, offer, sale}.
- `buy` is not in the set.
- `cheap` is in the set: one hit.
- `offer` is in the set: two hits, so return `true`.

Time O(n + m): one pass to build the set, one pass over the message. Space O(m) for the set.

The hits have to be counted per word, not per distinct word. A banned word that repeats in the message is a hit every time it appears.
