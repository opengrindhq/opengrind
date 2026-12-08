## Scan the stack every time

Keep the values in a plain list, in push order. `top` and `pop` are the end of the list. For `peekMax`, scan the list for the largest value. For `popMax`, find the largest value, take the copy nearest the end, and remove it. This is correct, and it is the first thing to say out loud. Each `peekMax` and `popMax` costs O(n), so with up to 10^5 calls and a large stack the total is far too slow. Time O(n) per max call, space O(n).

## Two structures that share one id per value

Give every push its own id, the number of values pushed before it. Keep two structures over the ids.

- A stack of ids in push order. `top` and `pop` read its end.
- A max-heap of (value, id) pairs. The largest value is on top, and between equal values the larger id, which is the newer push, comes first. That gives the copy nearest the top of the stack.

When an id is removed by `pop` or `popMax`, mark it as gone and do nothing else. Before reading either structure, drop the gone ids at its front (the top of the heap, or the end of the stack). Each id is dropped at most once from each structure, so the work adds up over all calls.

Walk through pushes 5, 3, 5 with ids 0, 1, 2. The heap top is (5, 2), since the newer 5 wins the tie. `popMax` takes id 2 and marks it gone. The stack is now ids 0 and 1, so `top` skips nothing and reads id 1, value 3. Each call is O(log n) for the heap, and `top` is O(1) once the stack is clean.
