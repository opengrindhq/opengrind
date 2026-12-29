## Try every leading letter, memoized

Words share nodes only while they begin the same way. We choose how every word begins, but the best order for one word depends on the others.

The brute force builds a trie for every mix of orders. A word such as `abca` has 12 orders, so five of them give 12⁵, about 250,000 tries. Most of those tries repeat the same work below the first few nodes.

A tempting shortcut is one fixed rule: put every word in alphabetical order. The picture below tries it on `bab`, `a`, `bb` and `a`. Watch where the two b's of `bab` end up.

<figure data-figure="letters-in-order"></figure>

The rule gives 6 nodes, and 5 is possible. It put `bab` next to `a`, where it saves one node. Next to `bb` it saves two.

### What a first letter decides

Look at the root alone. Each word needs a first letter. Words with the same first letter share one node, and the others go elsewhere for good.

Below that node, each word has its remaining letters, still in any order. That is the question we started with, on fewer letters. The picture below compares the two choices for `bab`.

<figure data-figure="first-letters"></figure>

So the cost of one choice is a sum. Count one node for each different first letter. Then add the fewest nodes for the words left under each. We can't tell which choice is best from the top, so we try them all and keep the smallest sum.

### Work out each set of words once

The same leftovers keep coming back. Their count depends only on which letters each word has left, not on how we got there. So we write every leftover in alphabetical order, use the whole set as a key, and store its answer. This is memoization: solve once, then read.

The picture below runs it. The top rows show the choice being counted, and the next row holds the stored answers. The tree has every set of words that came up. An orange box was solved before.

<figure data-figure="every-pick"></figure>

### Why nothing is missed

Every arrangement gives each word some first letter, and we try every combination of those. The same holds at each node below. Words under different nodes can never share again, so the smallest total for each part gives the smallest total overall.

Two slips break the sum. A node still counts when nothing is left under it: skip it, and `["a", "b", "c"]` gives 1 node instead of 4. And a first letter uses up one copy, not all of them: `["bb", "bb", "bb"]` needs 3 nodes, not 2.

Following the letter that most words hold is a guess too. In the example, `a` is in three words and `b` in two, but `bab` does better with `b`.

### Cost

With `n` words and three letters, one set of words has at most 3ⁿ choices of first letters. For five words that is 243. Each choice handles every word once.

Memoization keeps the number of sets small. Five random words of four letters lead to about seventy sets. So the time is O(3ⁿ) choices for each set, with O(n) work for each choice. The space is one stored number for each set.
