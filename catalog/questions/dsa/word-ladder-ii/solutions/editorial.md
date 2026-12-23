## Search every chain, then keep the shortest

Many words can come next, and several choices may lead to equally short chains. We need all of those chains, and none that is longer.

The simplest way is to follow every chain. Go from each word to every listed word one letter away, unless the chain already holds it. When a chain reaches `end_word`, save it and step back to try the other choices. This is depth-first search.

The picture below follows every chain from `red` to `rod`. Watch the second branch: it reaches `rod` too, by a longer way.

<figure data-figure="every-chain"></figure>

Returning every saved chain would be wrong here. So when the search ends, keep only the shortest ones. That is right, because every shortest chain is one of the chains followed.

### Cost

The time grows with the number of chains, and that number explodes. In a list where every word has many neighbours, 500 words are far too many. The chain being built holds each word at most once, which is O(n × m) space for `n` words of `m` letters. The saved chains come on top.

Most of that work is on chains that are already too long. We need to know how near each word is before we build any chain.

## Breadth-first rounds that record every parent

Search in rounds. Round 1 takes the start word and finds every word one step away. Round 2 takes those words and finds the new words one step from them. This is breadth-first search, and it reaches each word by the fewest steps.

One word may be reached twice in the same round. Both ways are equally short, so note both. We call the words that reached it its **parents**.

The picture below runs this from `bat` to `cog`. Watch `cot`: `cat` reaches it first, then `bot` reaches it in the same round and is noted too.

<figure data-figure="rounds"></figure>

A chain is now a walk back from `end_word`, from parent to parent, until it meets `begin_word`. Where a word has two parents, the walk splits. The picture below follows every split.

<figure data-figure="walk-back"></figure>

### Why it finds all of them, and only them

On a shortest chain, each word is reached one round after the word before it. So the word before it is always among its parents, and no shortest chain is lost.

Every parent is exactly one round nearer the start. So each walk back takes the same number of steps, and none can get stuck or be longer.

### Traps

- **Keep every parent, not just the first.** With one parent for each word, `diamond` returns one chain, but there are four.
- **Mark words as seen when the round ends.** Mark `cot` as soon as `cat` reaches it, and `bot` is never noted.
- **Skip words from the same round.** `cat` and `hat` are one letter apart, but both are one step from `bat`. Going through both adds a step.
- **The end word must be in the list.** If it isn't, return an empty list before searching.

### Cost

Each word is taken at most once. It makes 26 × m tries, and building and looking up each made word costs `m` steps. That is O(26 × n × m²) time for the search. Building the chains then adds time that depends on how many there are and how long they are.

A word has at most 25 × m parents, each a word of `m` letters. So the notes take O(n × m²) space at most. The walk back and the returned chains come on top.
