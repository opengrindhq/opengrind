## Check every root for every word

A word may start with several roots, and the list doesn't say which is the shortest. The one we want may come last.

The simplest way is to try them all. Split the sentence into words. For each word, compare every root with its front letters, and remember the shortest root that matches. If none matches, keep the word.

The picture below does this for the roots `card`, `car` and `dog`. Watch the letters at the front of `cardigan`: each root that starts the same reads them again.

<figure data-figure="scan"></figure>

This is correct, because no pair is skipped. But with 1,000 words, 1,000 roots and up to 100 letters in a root, it can take 100 million letter comparisons. For `W` words, `D` roots and a longest root of `L` letters, that is O(W × D × L) time, plus O(S) to split a sentence of `S` letters. The split words and the new sentence take O(S) space.

## Walk each word down a trie of roots

`card` and `car` start with the same three letters. If we store those letters once, reading them once checks both roots.

So put the roots into a tree with one letter on each node. A root starts at the empty top and moves down a letter at a time, adding a node where one is missing. This tree is called a trie. Mark the node where each root ends.

In the picture below, watch `car`: it adds no node, only a mark.

<figure data-figure="build"></figure>

Now read a word from its first letter and move down with it. A walk down the tree passes shorter roots before longer ones. So the first marked node is the shortest root the word starts with, and we can stop there.

The picture below walks the three words of the sentence. Each one ends in a different way: at a mark, at a letter with no node, and at the end of the word.

<figure data-figure="walk"></figure>

The rest of `cardigan` is never read, and `card` is never reached. The nine checks of the first approach are now three short walks.

### Why it's correct

The nodes on a walk spell the front of the word, one letter longer each time. A root starts the word exactly when its marked node is on that path. If the walk ends without passing a mark, no root starts the word.

Three mistakes break this:

- **Not stopping at the first mark.** Walking on finds the longest root. With the roots `a` and `ab`, the word `abc` becomes `ab`, but the answer is `a`.
- **Not marking where a root ends.** Then `cat` could be cut to `ca`, which is only the start of a root. A word with no mark on its path stays whole.
- **Taking the first match in the list.** With `help`, `he`, `hel`, the word `helpful` becomes `help`. The answer is `he`.

### Cost

Each letter of a root is one step when the trie is built. Each letter of the sentence is read at most once by a walk. With `R` letters in all the roots and `S` in the sentence, that is O(R + S) time.

A root's letter adds at most one node, so the trie takes O(R) space. The split words and the new sentence take O(S) more. In C++ and Java each node holds 26 child slots, one for each letter of the alphabet, which is a fixed amount.
