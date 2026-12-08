## Pattern

Keep the answers for each key in an order you can read from the front, and clean out the entries that have gone out of date when you reach them.

## Key insight

Replacing an index makes its old entry wrong, but finding and removing that entry in the middle of a heap is costly. Instead, leave the old entry, check it when it reaches the top, and drop it then. Every entry is dropped at most once.

## Questions that lead there

1. When an index is filled again, what happens to the number it held before?
2. Does an index need to be remembered under its old number?
3. If find asks for the smallest index, what do you need to keep for each number?
4. What is the cheapest way to get the smallest of a changing set of values?
5. When the smallest index in a set is no longer valid, what should happen to it?
6. How do you know whether an index that is on top still holds the number?

## Traps

- **Trusting an old index.** Ask: "After index 4 is replaced, is it still holding 7?" Let them run `trap-replace-hides-old`.
- **Keeping only the smallest index.** Ask: "If that index moves away, who is left holding the number?" Let them run `trap-replace-keeps-second`.
- **Forgetting the empty case.** Ask: "What should find return when nothing holds the number?" Let them run `empty-find`.

## Prerequisites

- Maps from keys to values, and from keys to collections.
- Priority queues or heaps, and what a heap's top gives you.
