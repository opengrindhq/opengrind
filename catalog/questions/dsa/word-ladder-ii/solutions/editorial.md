## Search every chain, then keep the shortest

Start from the begin word and try every one-letter change that lands on a word in the list. Keep the path so far, so a word is not used twice in one chain. When a chain reaches the end word, save it. At the end, keep only the saved chains that have the fewest words.

This is correct, because every shortest chain is one of the chains saved. It is slow, though. A dense list has many routes, and the number of routes grows very fast, so with 500 words the search does not finish in time. The cost is O(paths) time.

## Breadth-first rounds that record every parent

Search in rounds. Before the first round, only the begin word has been reached. Each round, look at every word from the last round, try every one-letter change, and collect the ones on the list that have not been reached yet. Each such word gets the list of words from the last round that reached it. Words reached in the same round never count as parents of each other, which keeps every chain shortest.

Stop after the round that reaches the end word. Then walk back from the end word through the parent lists, and each walk to the begin word gives one shortest chain.

On `cat`, `dog` with the list `cot, dot, cog, dog`:

| Round | Words reached | Parents |
|---|---|---|
| 1 | cot | cat |
| 2 | dot, cog | cot |
| 3 | dog | dot, cog |

Walking back from `dog` gives two chains: `cat, cot, dot, dog` and `cat, cot, cog, dog`.

Each word is expanded once, with 26 changes at each of its letter positions. That is O(26 · n · m²) time for `n` words of length `m`, and O(n · m) space for the parent lists, plus the work of building the output itself.
