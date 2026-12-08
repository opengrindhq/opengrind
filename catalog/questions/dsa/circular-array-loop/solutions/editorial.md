## Walk from every index

Pick a starting index and follow its jumps. Keep going while the direction stays the same. A walk that jumps onto its own index is a loop of one, which doesn't count, so it stops. If a walk comes back to its starting index, it has found a loop. Try every index as a start, since any index can begin a loop.

Each walk takes at most `n` steps, and there are `n` starts, so this is O(n²) time and O(1) extra space. That is fine for 5,000 values, but it repeats work that earlier walks already did.

## Label each index with its walk

Give every index a label: the start of the walk that reached it first. Begin a walk only at an unlabelled index. Stop when the direction changes, when an index jumps onto itself, or when the next index is labelled by an earlier walk. That earlier walk already went past this point without a loop, so this walk can't find one there either. If the walk reaches an index it labelled itself, it has gone round a loop, and every index on that loop jumps the same way, so the answer is `true`.

Each index is labelled once, so the work is O(n) time and O(n) extra space for the labels.

Walking through `[3, 1, 2]`:

- Start at index 0. It jumps 3 forward. Since 3 is 0 modulo 3, it lands on index 0 again. That's a loop of one, so the walk stops.
- Start at index 1. It jumps 1 forward to index 2. Index 2 jumps 2 forward, which wraps round to index 1. Index 1 carries this walk's label, so there is a loop, and the answer is `true`.
