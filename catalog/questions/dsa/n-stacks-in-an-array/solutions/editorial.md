## Scan the slot array

Keep one array of S slots. Each used slot remembers its value, its stack number and when it was pushed. Push looks for an empty slot. Pop looks through all the slots for the newest one with that stack number, clears it and returns its value. Each call takes O(S) time, and the space is O(S). This is correct, but it does a full pass on every call, so the work grows with S times the number of calls.

## Free slot chain

Chain every unused slot into one list of free slots, with a head pointer to the first one. Each stack keeps its own top slot. Each used slot points to the slot beneath it in the same stack.

- Push: if the free head is empty, return false. Otherwise take the head slot, store the value, and link that slot on top of the stack.
- Pop: if the stack's top is empty, return -1. Otherwise unlink the top slot, return it to the free chain, and return its value.

Each call changes only a few links, so each call is O(1) time. The space is O(N + S) for the tops and the slots.

Walkthrough on example-1, with N = 3 and S = 6. push(1, 0) takes slot 0. push(2, 1) takes slot 1. push(3, 0) takes slot 2 and sits on top of slot 0. pop(0) returns 3 and gives slot 2 back to the chain. pop(2) finds no top, so it returns -1. push(4, 2) takes slot 2 again and returns true.
