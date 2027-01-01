## Try every word at every spot

Many words may fit at the start of the target, and the cheapest choice now can cost more later. So we can't pick one and move on.

But the letters after a point don't care how we got there. Only the lowest total to reach that point matters. So keep one box for each number of letters built. Box `i` holds the lowest total that spells the first `i` letters. Working out a big answer from smaller saved ones like this is called dynamic programming.

From each box we can reach, compare every word with the letters after it. Each word that fits gives a total for the box where it ends.

<figure data-figure="every-word"></figure>

It is right, because a word always ends further along. By the time we stand on a box, every way into it has been tried. But 50,000 words at 50,000 boxes is 2.5 billion comparisons. The time is O(n × S), where n is the target's length and S is the total length of the words. The boxes take O(n) space.

## Walk a trie of the words

Comparing words one at a time reads the same letters again and again. Words that begin alike could share that work.

So put the words in a trie, or prefix tree. Each node holds one letter, and words that begin alike share a path from the root. The node where a word ends holds its cost. If a word is listed twice, keep the cheaper cost.

<figure data-figure="build"></figure>

Now one walk from a box finds every word that fits there. Start at the root, read the target's letters, and move one node down for each. Stop when there is no branch for the next letter.

<figure data-figure="walk"></figure>

The number of words no longer matters, but their length does. Take a target of 50,000 letters `a`, with the words `a` and 25,000 letters `a`. Every box starts a long walk over letters already read, over 900 million steps in all. The time is O(n × L + S), where L is the longest word. The tree and the boxes take O(S + n) space.

## Link the trie and read the target once

The walks overlap. After a walk has read `abc`, we know the last letters are `bc`, yet the next walk reads them again.

So give each node a link. A node stands for the letters on its path. Its link goes to the longest shorter ending of those letters that is also in the tree. For `abc` that is `bc`, and for `bc` it is `c`.

Fill the links one level at a time. A node's parent is higher up, so its link is ready. Follow it, then take the branch for the node's own letter. If there is no such branch, keep following links, down to the root if need be.

<figure data-figure="links"></figure>

Now read the target once. If the node has a branch for the next letter, move down. If not, follow links until a node has one. A trie with these links is the Aho-Corasick automaton.

Every word that ends at this letter is on the node or along its links. Each one gives a total: the box where it starts, plus its cost.

<figure data-figure="sweep"></figure>

The code also works out `out` for each node: the nearest node, itself or along its links, where a word ends. So it jumps over nodes that end no word.

### Why nothing is missed

We always stand on the longest ending of the letters read that is in the tree. Any word ending here is that ending or a shorter one, so the links reach it. Taking only the word on the node itself fails: in the first example it returns 9, not 8.

### Cost

The tree has at most S + 1 nodes, and building it with its links takes O(S) time. Reading the target goes down one node per letter at most, and every link followed goes back up. So that is O(n) moves in all.

Words ending at one letter all have different lengths. Lengths 1, 2, 3 and so on up to k add up to about k²/2, which can't pass S. So at most about √(2S) words end at any letter, 315 when S is 50,000. The total time is O(S + n × √S), and the space is O(S + n).
