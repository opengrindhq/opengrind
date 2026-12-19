## Pattern

Two pointers on one list, one moving twice as fast as the other. On a list that ends, the fast one reaches the end. On a list that loops, the fast one comes round behind the slow one and catches it.

## Key insight

Inside a loop, the fast pointer gains exactly one node on the slow one at each step. A gap that shrinks by one can't be jumped over: it reaches zero, and zero means both are on the same node.

## Questions that lead there

1. Show `question`. If you walk this list from head, when do you stop?
2. What tells you, during the walk, that you are going round and not just walking a long list?
3. Could you remember everything you have passed? Show `remember`, then step through it.
4. What exactly goes in the set: the value or the node? Show `value-trap` and step through it. Why is its answer wrong?
5. How much memory does the set use for a list of 10,000 nodes? Can we get by with a fixed amount?
6. Picture two runners on a track, one twice as fast. What happens if the track has an end? And if it is a loop?
7. Show `two-speeds`, then step through it. Once fast is behind slow, what happens to the gap at each step?
8. Could fast jump over slow without landing on it?
9. Show `run-off` and step through it. slow and fast both stand on a 2. Why is that not a meeting?
10. What must the loop check before fast moves two links?

## Traps

- **Comparing values.** Ask: "Can two different nodes hold the same number?" Let them run `repeat-values`.
- **Only checking for a loop back to the head.** Ask where a loop's last link can lead. Let them run `tail-to-middle-trap`.
- **Following an empty link.** Ask what fast does on the last node, and on an empty list. Let them run `empty` and `one-node`.
- **Stopping at the start.** Both pointers begin on head, so checking for a meeting before the first move says every list loops. Let them run `two-straight`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node, not at equal values.
- What a set does: answers "is this in here?" in about constant time.
