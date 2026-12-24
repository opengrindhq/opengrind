## Walk the swaps of each word

Two words can share a group without being friends. A chain of other words may link them. So comparing two words on their own can't tell you whether they belong together.

We can follow the chains. A friend is one swap away, so a word's friends can be made from the word itself. Try every swap of two letters, and look each result up in the list. Each hit that is new joins the group, and waits for its own turn. When no word is waiting, the group is complete. Then start again from the next word not reached yet.

The picture below runs this on the fourth example. Watch how `badc` gets in: it is no friend of `abcd`, but the walk reaches it through `bacd`.

<figure data-figure="walk"></figure>

Each walk collects one whole group, so the number of walks is the answer. The lookup compares whole words, so copies of a word are reached together.

This is correct, but slow for long words. A word of 300 letters has 44,850 swaps, and each result is a new word of 300 letters to build and look up. Over 300 words, that is about 4 billion letters. The time is O(n L³), for `n` words of length `L`. The words kept take O(n L) space.

## Compare every pair and join friends

Almost none of those swaps is in the list. There are at most 300 words, so compare the words with each other instead. That is at most 44,850 pairs for the whole list.

Can one look at two words tell whether they are friends? Count the places where they differ:

- **No place:** they are the same word, so they are friends.
- **Two places:** everything else matches, and both words hold the same letters. So the two letters left over must be the same two, the other way round. One swap fixes both places: friends.
- **More than two:** a swap changes only two places, so one swap is not enough.

They never differ in exactly one place, because then their letters would not be the same.

Now keep the groups. Each word starts as a group of its own, and each pair of friends joins two groups. Every word points at a parent. A word that is its own parent is a root, and names its group. To join two groups, find both roots and point one at the other. This is union-find. If both words lead to the same root, they are already together, and nothing changes.

The picture below runs it on the same example. Watch the pair of words 1 and 3: they are friends, but no arrow is added. The last pair, words 3 and 4, are not friends, yet the arrows already put them in one group.

<figure data-figure="join"></figure>

So `groups` starts at `n` and drops by one only when two different roots meet. Here it goes from 5 to 2.

### Why nothing is missed

Every pair is compared, so every friendship is seen. If a chain links two words, each link in it puts its two words under one root. So the whole chain ends under one root. And roots are joined only for friends, so words with no chain between them stay apart.

Three shortcuts break this:

- **Comparing only neighbours in the list.** In `bridge-trio`, the first and third words are friends, but they are never compared.
- **Taking one away for every pair of friends.** The fourth example has four such pairs, so 5 − 4 gives 1. One of those pairs was already in one group, and the answer is 2.
- **Skipping identical words.** In `identical-pair`, two copies of `ab` are one group, not two.

### Cost

There are about n²/2 pairs, and each comparison reads up to `L` letters. The time is O(n² L): about 13 million letters at most, not 4 billion. Finding roots adds little, because each climb shortens the path for the next one.

The parents take O(n) space. The Python code also turns each word into one big number, so that it can compare two words in a few fast steps. Those numbers take O(n L) space.
