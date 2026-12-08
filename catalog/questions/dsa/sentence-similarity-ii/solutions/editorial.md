## Join similar words into families

Similarity that carries through chains means that two words are similar exactly when they belong to the same family. A family is a set of words linked, directly or through other words, by pairs.

Build the families with a union-find structure. Each word starts as its own family. For every pair, find the family of each word and join the two. Finding a family follows parent links to its top word, and halving the path as it goes keeps the work small.

Then compare the sentences position by position. Two words at the same position are fine if they are equal, or if they belong to the same family. If any position fails, the sentences are not similar. Equal lengths are checked first.

Time is close to linear: the pairs and the words are each handled a small, nearly constant number of times. Space is O(p) for p pairs, to hold the families.

## Walkthrough

Take the first sentence `I like tea` and the second `I enjoy coffee`, with pairs like and enjoy, and tea and coffee. The pairs join like with enjoy, and tea with coffee. Position one is I against I, which are equal. Position two is like against enjoy, which share a family. Position three is tea against coffee, which also share a family. So the sentences are similar.
