## Try every subsequence

The rules are easy to check for two words. The hard part is which words to skip: a word that fits now may lead nowhere.

The plain way is to try every choice. Each word is picked or skipped. For each choice, check both rules on every two neighbouring picks, and keep the longest choice that passes.

This is correct, since the answer is one of those choices. But `n` words give 2^n choices, and checking one compares up to `n` pairs of words of length `L`. The time is O(2^n · n · L), and the space is O(n) for the picks. With 1,000 words it never finishes.

## Longest chain ending at each word

Call a valid pick a chain. To add a word to a chain, you check it against the chain's last word only. Nothing earlier matters.

So of all the chains that end at the same word, only the longest is worth keeping. Any word that could extend a shorter one could extend the longest one too.

Keep two notes for each position. `best` is the length of the longest chain that ends there. `prev` is the position of the word just before it in that chain, or -1 for none.

To fill them for a word, look at every earlier word that may come right before it: another group, the same length, one letter different. Join the one with the largest `best`, and add 1. If no word fits, the chain is the word alone, with `best` 1.

The picture below fills both notes for the fourth example. Watch bog at position 6. Both cog and bag may come before it. It joins cog, not the nearer bag, because cog's chain is longer.

<figure data-figure="ending-here"></figure>

This is dynamic programming: each answer is worked out once, from finished answers to its left.

### Getting the words back

The largest `best` says how long the answer is. The links say which words are in it. Start at the word with the largest `best`, take it, and go to the position in its `prev`. Stop at -1. The picture below does this.

<figure data-figure="walk-back"></figure>

The words come out last to first, so the code reverses them.

### Why it is right

Every chain ends at some word, so the longest one is counted at its last word. The word just before that one fits it, and we tried every earlier word that fits. Each of their `best` values was final, because we go left to right.

### The traps

**Keeping each word that fits.** Start with the first word, and keep a word whenever it fits the last one kept. This fails on the words cat, bat, cot, cog, dog with groups 1, 2, 2, 1, 3. The picture below runs it. Watch what keeping bat does to cot.

<figure data-figure="greedy"></figure>

It returns two words, but cat, cot, cog, dog is valid. Keeping a `best` for every word avoids choosing too early.

**Looking back only one word.** Picks can skip words. On `["abc", "zzz", "abd"]` with groups 1, 2, 3, abd must look past zzz to find abc.

**Ending at the last word.** In the fourth example, the last word is hat, whose chain has two words. The chain ending at bog has four. Start the walk at the largest `best`.

### The cost

Each word looks at every word before it, about n²/2 pairs. That is 500,000 pairs for 1,000 words. Comparing two words takes up to `L` letters, at most 10 here, so the time is O(n² · L). The two notes and the picked words take O(n) space.
