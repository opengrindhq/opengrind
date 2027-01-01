## Recount the prefixes for every removal

Every removal leaves a slightly different list, and each list has its own answer. Yet only one word has changed. The hard part is not doing all the work again.

The simplest way does do it all again. Leave one word out, then count every prefix of every other word in a hash map. The longest prefix with a count of at least `k` gives the answer.

The picture below runs this on the first example, one removal at a time.

<figure data-figure="recount"></figure>

It is correct, because a prefix is shared by `k` words exactly when `k` of the words start with it. But 50,000 two-letter words make about 5 billion prefixes to count, over all the removals. With `n` words, `S` letters in all and a longest word of `L` letters, that is O(n × S × L) time. Cutting out one prefix costs up to `L` too. The counts for one removal take O(S × L) space.

Look at the counts from one step to the next. Most of them never move. We want to count once, and then work out only what one removal changes.

## Count the words through each node of a trie

Store the words as paths from one root, a node for each letter. Words that begin alike share the top of their paths. Each node stands for one prefix, and its count says how many words start with that prefix. This tree is called a trie.

The picture below adds the five words. Watch the counts rise where words share a path.

<figure data-figure="build"></figure>

Taking a word out lowers the counts on its own path by one. No other count changes. So each answer has two parts:

- **On the path:** the deepest node that still has `k` words after losing one.
- **Beside the path:** the deepest node with `k` words in any branch that leaves the path.

The second part would be slow if we searched those branches for every removal. But their counts never change, so we can search once. For each node, work out `best`, the length of the longest shared prefix there or below. It is -1 when there is none.

A child is always made after its parent. So we go through the nodes from the last one made to the first, and the nodes below are always ready.

<figure data-figure="deepest"></figure>

Now each removal is one walk down the word's path. At each node, check its count less one. Then read `best` for every child that is not the next node on the path. The picture below does this for all five words.

<figure data-figure="removals"></figure>

Removing `cat`, `dog` or `cab` leaves `car` shared, so a branch beside the path gives 3. Removing `car` or `cart` takes one of the two words that start with `car`. Then the path gives the answer, 2.

### Why it is correct

Every node is either on the removed word's path or inside one branch that leaves it. The path is checked with its new counts. The branches kept their counts, so `best` is still right for them. No node is missed, and the longer of the two parts is the answer.

Two slips are easy to make. One is to compare a count on the path with `k` before taking the removed word off. On `["ab", "ac"]` with `k = 2`, that gives 1, but only one word is left and the answer is 0. The other is to stop at the word's last letter without reading the branches below it. On `["aaa", "b", "aa"]` with `k = 1`, removing `aa` must give 3, from `aaa`.

### Cost

The trie has at most `S + 1` nodes, where `S` is the total length of the words. Each node looks at up to 26 children when `best` is worked out. All the walks together visit `S + n` nodes: one for each letter, and the root once for each word. Each visit reads up to 26 children again. That is O(26 × S) time. The nodes, each with up to 26 links, take O(26 × S) space.
