## Pattern

Two views of the same items, kept in step by marking an item as removed in one place and skipping it in the other.

## Key insight

Removing the maximum from the middle of a stack is the hard part. Give each value an id, keep the stack order and a max-heap over the same ids, and mark an id gone when either structure removes it. Each structure then skips the gone ids lazily, and nothing is ever searched for.

## Questions that lead there

1. What does it cost to find the maximum by looking at every value?
2. When the maximum is removed from the middle, what has to change for the stack, and for the maximum?
3. How can the second structure refer to the same item as the first?
4. When values tie, which copy should the maximum structure hand out?

## Traps

- **Taking the oldest copy of a tied maximum.** The copy nearest the top should go first. Let them run `tie-remove-top`.
- **Leaving a popped maximum on the stack.** Once popMax removes a value, top must not see it. Let them run `forgets-stack`.
- **Scanning for the maximum on every call.** That is correct but far too slow on long sessions. Let them run `large-monotone`.

## Prerequisites

- A binary heap, and how to push, pop and read its top in O(log n).
- Storing a pair of values in a heap and breaking ties by the second value.
- A stack built from a list, with removal at the end.
