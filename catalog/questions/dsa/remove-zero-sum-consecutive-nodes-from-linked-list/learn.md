## Pattern

Prefix sums on a linked list. The same running total at two places means the nodes between them add up to zero.

## Key insight

If the total comes back to an old value, everything added since then adds up to zero. Remember the last node for each total, and one link can skip the whole stretch, with any smaller runs inside it.

## Questions that lead there

1. Show `question`. Which runs add up to zero here, and what is left?
2. How would you find such a run with no cleverness at all? Show `rescan`, then step through it.
3. In that picture, which values were added up more than once?
4. Keep one total from the front instead. Show `totals` and step to the first green pair. What does it mean when a total comes back?
5. Which nodes make up the zero run: is the first green node in it? Is the second?
6. The total may come back several times. Which of those nodes should the table keep?
7. The table is full. What should each node link to? Show `jump`, then step through it.
8. After a jump, is the running total still right? Why?
9. What happens to a run inside a longer run? Show `nested`.
10. Could we cut during the first walk? Show `old-totals`, then step through it.

## Traps

- **Scanning once.** After a cut, another run can start at the same place. A single scan moves on and misses it. Let them run `trap-after-cut`.
- **Old totals of cut nodes.** Cutting during the first walk leaves the totals of cut nodes in the table. Let them run `trap-stale-link`.
- **Keeping the first node for each total.** A later node then links back to an earlier one, and the walk never ends. Let them run `example-1`.
- **No dummy node.** A run can start at the head, and then no node stands before it to change. Let them run `example-3`.
- **Returning the old head when nothing is left.** The answer is then an empty list. Let them run `whole-list-zero`.

## Prerequisites

- Walking a linked list and changing next links.
- Running totals over a list of numbers.
- Hash maps: storing and looking up a value by its key.
