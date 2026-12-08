## Rescan until nothing changes

Keep a set of entered rooms, starting with room 0. Go through every room, and whenever a room is in the set, add the keys it holds. Keep sweeping until one full sweep adds nothing. The answer is whether the set covers all n rooms. This is correct, because each sweep is safe and the loop stops only when no key opens anything new. But a sweep may open just one room, and a chain of rooms can need one sweep per room. With n rooms and K keys that is O(n * (n + K)) time.

## Search outward from room 0

Treat each key as a pointer from one room to another, and ask which rooms can be reached from room 0 by following those pointers. A depth-first search does this in one pass. Start a stack with room 0, marked as entered. Pop a room, and for each of its keys whose room is not yet entered, mark that room and push it. Each room goes on the stack once, and each key is read once. That is O(n + K) time, and O(n) space for the marks and the stack.

Take the first example, `[[2], [3], [], [1, 0]]`. Start with room 0, which holds key 2, so room 2 is entered. Room 2 holds no keys, and the stack is empty. Two rooms are entered out of four, so the answer is false. Rooms 1 and 3 hold the keys to each other, but neither can be entered first.
