## Search along the pairs at each position

Two words can be similar when no pair names them both. In the fourth example, `tasty` is similar to `good`, and `good` is similar to `nice`. So `tasty` is similar to `nice`, and only the chain says so.

First compare the lengths. If they differ, the answer is `false`. Then take one position at a time and look for a chain.

Draw a line between the two words of every pair. Start at the first sentence's word and follow lines to every word you can reach. If the second sentence's word turns up, this position holds. If the lines run out first, the answer is `false`.

The picture below runs this on the fourth example. Watch how far each search spreads before it can stop.

<figure data-figure="search"></figure>

A search never misses a chain, because it follows every line from every word it reaches. It remembers the words it has seen, so a ring of pairs can't trap it.

But each position starts again and forgets what the last search found. With 1,000 positions and a chain of 1,000 words, that is hundreds of thousands of steps along the same lines. For `n` positions and `p` pairs it takes O(n × p) time. The lines take O(p) space.

## Join similar words into families

The pairs never change from one position to the next. **So the words split into fixed families, and two words are similar exactly when they are in the same family.** We can work out the families once, before looking at the sentences.

Give each family one word that stands for it, called its root. Every word points at a parent, and the root points at itself. To find a word's root, follow parents until a word points at itself. This structure is called union-find.

For each pair, find the root of both words and point one root at the other. Then compare the sentences. At each position the two words must be equal, or have the same root.

The picture below runs both parts on the fourth example. Watch the pair `good`, `nice`: only one arrow is new, but it moves `good` and `tasty` together.

<figure data-figure="join"></figure>

### Why it is right

Each pair joins the families of its two words, so every chain of pairs ends up inside one family. Nothing else joins families, so two words share a root only when a chain links them.

A word that is in no pair is a family of its own. So `lunch` and `snack` have different roots, and the answer is `false`.

### Join the roots, not the words

It is tempting to point `x` straight at `y`. But `x` may already have a parent, and the new arrow replaces it. Here, pointing `good` at `nice` cuts it off from `tasty`.

The same shortcut can make a loop with no root in it. On the pairs `[a, b]`, `[a, b]`, `[b, a]`, `a` ends up pointing at `b`, and `b` at `a`. A plain walk to the root would then never end. Path halving hides the loop, but the lost arrow is still lost.

### Cost

There are `p` joins and up to `n` comparisons, and each takes two walks to a root. On the way up, the code points words at their grandparents, so later walks are shorter. This is called path halving. It keeps the total at O((n + p) log p) time.

The parents take O(p) space. A word in no pair is added only when it is compared with a different word, and that comparison ends the run.
