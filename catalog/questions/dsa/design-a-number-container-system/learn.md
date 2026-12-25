## Pattern

One heap per number, with lazy deletion: leave a stale entry where it is, and drop it when it reaches the front.

## Key insight

A stale entry can give a wrong answer only from the front of the heap. So a change adds a new entry and never searches for the old one. A find checks what the front index holds now, and drops it until the two agree or the heap is empty.

## Questions that lead there

1. Show `question`. After the first four calls, which indices hold 3?
2. What is the simplest way to answer a find correctly after any change? Show `scan`, then step through it.
3. What does a find cost there, with 50,000 filled indices? What about 50,000 finds?
4. A find wants one index. What goes wrong if we keep only the smallest index for each number? Show `kept-smallest`, then step through it.
5. So what must each number remember? What keeps its smallest item in front while items are added?
6. Now index 8 changes from 3 to 6. Where is its old entry, and what would it cost to find?
7. Suppose we leave that entry where it is. When could it give a wrong answer?
8. How can you tell that the front entry is stale? Show `front-check`, then step through it.
9. Can dropping an entry ever lose an index that still holds the number?
10. Show `whole-test`. How many entries can be dropped in all, over every find?

## Traps

- **Trusting the front.** An index that was given another number is still in its old heap. Let them run `trap-replace-hides-old`.
- **Keeping only the smallest index.** When it moves away, the next one was never kept. Let them run `trap-replace-keeps-second`.
- **Dropping only one stale entry.** Two can wait in front, and the heap can end up empty. Let them run `example-4`.
- **Returning the first index found.** The first one filled may not be the smallest. Let them run `duplicate-indices`.
- **Reading the front of an empty heap.** Nothing may ever have held the number. Let them run `empty-find`.

## Prerequisites

- Looking up a value by its key in a hash map.
- What a heap offers: the smallest item in front, and O(log n) to add an item or remove the front one.
