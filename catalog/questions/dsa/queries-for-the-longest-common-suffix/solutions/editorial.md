## Compare with every container word

A query can match many container words, and we don't know which one shares the most until we have looked.

The simplest way is to look at all of them. Line the query up with a container word at their last letters. Count matching letters from the end until two differ.

Keep the best word so far. A longer shared ending always wins. On a tie, the shorter word wins. If the lengths tie too, the earlier word stays.

The picture below does this for the queries `atop`, `op` and `cat`. Green marks the best word in each row.

<figure data-figure="scan"></figure>

It is correct, because no pair is skipped. But 10,000 queries and 10,000 words make 100 million pairs, and each pair may take many letters to compare. That is O(Q × N × L) time for `Q` queries, `N` container words and `L` letters in a word. The space is O(1) besides the answer.

Much of that work repeats. `hop`, `stop` and `top` all end in `op`, yet a query ending in `op` compares those two letters three times, once for each word.

## Trie of words read from the end

Words with the same ending can share the work, if that ending is stored once.

So put the container words into a tree with one letter on each node. A word starts at the root and goes down from its last letter to its first, adding a node where one is missing. Each node now stands for one ending. This tree is called a trie, and here the words go in backwards.

One thing is still missing. A query that stops at a node needs the best word with that ending, and there may be thousands. But they all passed through that node on their way in. So let each node hold the index of the best one, and update it as each word passes: the shorter word wins, and the earlier word stays on a tie.

In the picture below, watch the node `t`, below `p` and `o`. It first holds `stop`, until the shorter `top` arrives.

<figure data-figure="build"></figure>

Now each query walks down from the root, reading its own letters from the end. It stops when a letter has no node, or when it runs out of letters. The number at that node is its answer.

<figure data-figure="walk"></figure>

`cat` never leaves the root. It shares nothing with any word, so every word ties and the shortest wins. The root holds exactly that word, because every word passes the root.

### Why it's correct

The walk stops at the longest ending of the query that some container word has. The words that share it are exactly the words that passed through that node. The node kept the shortest of them, and the earliest among equals. That is the rule we were given.

Three mistakes break this:

- **Keeping the first word that reaches a node.** With container words `xbcd` and `bcd`, the query `cd` then gets index 0. The answer is 1, the shorter word.
- **Replacing the held word when lengths are equal.** With `ab` twice, the query `b` then gets index 1. The answer is 0, the earlier word.
- **Holding nothing at the root.** A query like `zzz` may share no ending at all, and it still needs the shortest word.

### Cost

Each container letter is one step down on the way in, and each query letter is at most one step down when it is looked up. With `S` letters in both lists together, that is O(S) time: at most a million steps.

Each container letter adds at most one node, so the space is O(S) too. The C++, Java and JavaScript versions keep 26 child slots for each node, one for each letter of the alphabet. That is a fixed amount for each node.
