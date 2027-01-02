## Build a lookup table

The two lists are matched only by position. We are given a name, though, and we don't know where it sits.

The simplest way is a scan: compare `state` with each name in `states`, from the left. When one matches, return the capital at the same position. It is correct, because the state is always in the list. It may read every name, so it takes O(n) time, where `n` is the number of states. It needs no extra space.

For one question, that is as fast as any solution can hope to be. The trouble starts with the second question. The scan remembers nothing, so it starts again from the first name. With 100,000 states and 100,000 questions, that can be 10 billion comparisons.

### Turn names into keys

Positions are only the link between a state and its capital. We can read each link once and keep it, in a table that maps each state to its capital. After that, the name itself leads to the answer.

1. Start with an empty table.
2. At each position, add an entry: that state, mapped to that capital.
3. Look up `state` in the table and return its capital.

The picture below runs this on the first example, asking about Iowa. Watch the last step: once the table is complete, one lookup in it gives the answer.

<figure data-figure="fill-then-ask"></figure>

A table that finds a value by its key like this is called a hash map.

### Why it's correct

Every position is added, so every state in the list has an entry. The state asked about is in the list, so the lookup always finds one.

That entry is also the right one. Each state appears once, so no later entry can replace it. Capitals may repeat, and that does no harm, because we look up by state.

### Where it goes wrong

**Stopping one position early.** This slip can hit the scan or the loop that fills the table. The picture below shows a scan whose loop runs to `len(states) - 1`. We ask about Idaho, the last state.

<figure data-figure="last-skipped"></figure>

It returns an empty text, but the answer is Boise. Any other state in that list would have hidden the mistake.

**Mapping capitals to states.** Suppose four states all have the capital X. Then the table keeps one entry for X, and three of the states are lost.

**Accepting a partial match.** Region 1 is the start of Region 10, but they are different states. Compare whole names.

### Cost

Each position is added once, and adding an entry takes constant time on average. So building the table is O(n) time. The lookup is constant time on average. The table holds one entry for each state, so it takes O(n) space.

For a single question, the table saves no time over the scan, and it costs that extra space. It pays off when many questions use the same lists. The 100,000 questions above then need 100,000 entries and 100,000 lookups, not 10 billion comparisons.
