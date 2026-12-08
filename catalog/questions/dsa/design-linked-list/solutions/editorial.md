## Array-backed

Keep the values in an array in order. Each call is one insert, append, delete or read. Inserting at the front shifts every value, so each call is O(n). It gives the right answers, and at 2,000 calls it is fast enough, but it is not the exercise: the statement asks for a list built from nodes. Use it to check the rules before you build the nodes.

## Linked nodes, walk to the end

Link the nodes together and keep a count. To add at the tail, walk from the front to the last node, which costs O(n). Every other operation walks to the node just before its position. Still O(n) per call, but nothing shifts.

## Placeholder, tail pointer and count

Start with a placeholder node in front of the first value. Then the front is never a special case: adding at the front is just an insert after the placeholder. Keep a pointer to the last node, so adding at the tail is one link. Keep a count, so the bounds are checked in constant time.

Take the list `1 2 3`, then `add_at_index(1, 9)`:

| Step | Placeholder then | Tail | Count |
|---|---|---|---|
| start | 1 → 2 → 3 | the node holding 3 | 3 |
| walk to the node before position 1 | stop at the node holding 1 | unchanged | 3 |
| link 9 after it | 1 → 9 → 2 → 3 | unchanged | 4 |

Adding at the tail takes O(1). The middle operations walk to the node before the position, so they take O(index). When removing the last value, move the tail back to the node before it.
