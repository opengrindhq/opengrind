## Compare every pair of words

From most words there are several moves, and nothing on the word says which one leads to `end_word` soonest.

So first find every move. Two words are a move apart when exactly one letter differs. Compare every pair of words, and link the ones that pass. A ladder is then a path along the links.

The picture below links `cold`, `warm` and the words between them.

<figure data-figure="pairs"></figure>

Now we need the shortest path. A tempting search follows the first link it finds, then the first link from there, until it meets the end word. The picture below runs that wrong search from `mole` to `mile`.

<figure data-figure="detour"></figure>

It returns 7. But `mole` becomes `mile` in one move, so the answer is 2. The search went deep before it had looked at everything near.

Look near first instead. Take every word one move from the start, then every word two moves away, and so on. A queue gives that order: new words join the back, and the next word comes off the front. This is breadth-first search.

Step through the picture below. Each row down is a ladder one word longer. Watch `ward`: `card` reaches it first, so when `word` points at it too, nothing changes.

<figure data-figure="rounds"></figure>

### Why the first arrival is the shortest

Words leave the queue in order of ladder length. So the first word to reach `ward` has a ladder at least as short as any that comes later. A second visit could never improve it. That is why each word joins the queue once, and why we can stop when `end_word` comes off.

### Cost

For `n` words of `m` letters, there are about n² / 2 pairs, each compared letter by letter. That is O(n² × m) time. With 5,000 words it is about 12.5 million comparisons, most of them for pairs that don't link.

A word has 25 other letters to try in each of its `m` places, so it has at most 25 × m links. The links take O(n × m) space. The search is fast; finding the links is the slow part.

## Breadth-first search with one-letter changes

A word can only move to 25 × m others. So make those words, and don't search the list for them.

Put the list in a set, a table that finds a word without scanning. Take a word off the queue. Change each letter in turn to all 26 letters, and look up every word that makes. The ones in the set are the neighbours.

The picture below goes from `pig` to `dog`, one letter place a step. When a made word is on the list, it is crossed off and joins the queue.

<figure data-figure="changes"></figure>

The order of the search is the same as before, so the answer is right for the same reason. Crossing a word off means nothing can queue it twice.

### Traps

- **The end word must be on the list.** For `cold` to `warm` with only `cord`, `card` and `ward` listed, the answer is 0. Check this before searching.
- **Count words, not moves.** The start word counts as 1, so two words a letter apart give 2.
- **Cross a word off when it joins the queue,** not when it leaves. Otherwise several words can add it while it waits.
- **The start word may be on the list.** Take it out first. It saves a wasted visit; the answer is the same either way.

### Cost

Each word is taken at most once. It makes 26 × m tries, and building and looking up each made word costs `m` steps. That is O(26 × n × m²) time. For 5,000 words of 10 letters it is about 1.3 million tries.

The set and the queue hold each word at most once, so space is O(n × m).
