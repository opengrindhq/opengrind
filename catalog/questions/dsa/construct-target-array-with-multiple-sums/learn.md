## Pattern

Work from the finished array back to the start, always changing the largest entry, and let a single step cover many repeats.

## Key insight

The entry set last is the largest one, and it holds the sum of everything. Taking that move back gives its earlier value. Undoing the same entry again and again only takes away the sum of the others, so the remainder after one division says where it ends up.

## Questions that lead there

1. Building forward from all ones, which entry do you change at the last move, and how big is it?
2. If that entry was set from the sum, what did it hold just before?
3. Can you undo the same entry twice in a row? What happens to its value each time?
4. What does undoing that entry many times at once look like?
5. When can you stop, and when must you say no?

## Traps

- **Undoing one subtraction at a time.** Ask how many rounds a huge value next to two small ones needs. Let them run `huge-pair-small-rest`.
- **Checking the largest entry only once.** Ask what happens to that entry after it changes. Let them run `one-step-trap`.
- **Rejecting a zero remainder.** Ask what the others sum to when there is one other entry. Let them run `pair-with-one`.

## Prerequisites

- Priority queues and their pop and push costs.
- Remainders and why dividing by a sum can repeat a subtraction.
- Sums that can grow past 32 bits.
