## Compare every pair of positions

Each position pairs a letter with the word under it. One pair alone is never wrong. It is wrong only because of another pair, which may sit anywhere in the sentence.

First split the sentence into words. If there isn't exactly one word for each letter, the answer is `false`.

Now take any two positions. If they have the same letter, they must have the same word. If they have different letters, they must have different words. So the two questions "same letter?" and "same word?" must get the same answer.

The picture below asks them for `pattern = "xyyx"` and `s = "red blue blue green"`. Watch the last step, where the first and last positions disagree.

<figure data-figure="every-pair"></figure>

It is correct, because it asks about every pair, and each broken rule shows up in some pair. But a sentence that matches has no early stop. With `m` words that is O(m²) comparisons, or 90,000 for 300 words. The list of words takes O(n) space, where `n` is the number of characters in the input.

Most of that work asks again about letters and words we have already met. We can write down what we learned instead.

## Keep two maps, one each way

A map stores a value for a key, and finds it again in one lookup. Keep one from each letter to the word it stands for. When a letter comes back, look up its word. It must be the word at this position.

### One map is not enough

The picture below runs that single map on the fourth example, `xyyz` and `red blue blue red`. Watch the last step. `z` is new, so the map has nothing to say about it. But `red` already belongs to `x`.

<figure data-figure="one-way"></figure>

The map can answer "which word does `x` stand for?" It can't answer "which letter has `red`?" without searching every entry.

### A map for each direction

So keep a second map, from each word back to its letter. Every pair must agree with both. If either holds a different partner, return `false`. Otherwise write the pair in both.

Here is the same input again. This time the second map objects.

<figure data-figure="two-way"></figure>

The first map still has its own job. Take `xyyx` and `red blue blue green` again. The letter `x` comes back over a new word. No letter has `green` yet, so only the first map objects.

<figure data-figure="changed-word"></figure>

When no pair clashes, the answer is `true`. The first example ends that way.

<figure data-figure="all-agree"></figure>

### Why it is correct

Once the lengths match, there are only two ways to fail. A letter gets two words, or a word gets two letters. The first map catches one and the second catches the other, at the first pair that breaks a rule. If neither objects, the first map says which word each letter stands for.

Counting is not enough. `abab` and `x y y x` both have two different values, yet the answer is `false`: the first `a` meets `x`, and the second meets `y`.

Check the lengths before the loop. With `abab` and `kiwi plum`, both words fit their letters, but two letters have no word.

### Cost

Splitting the sentence reads every character once. Each pair then takes a few lookups, and a lookup reads its word. In all, that is O(n) time on average, for `n` characters in the input. The list of words takes O(n) space. The maps stay small: with 26 letters, each holds at most 26 entries.
