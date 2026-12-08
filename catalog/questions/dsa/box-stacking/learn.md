## Pattern

A longest chain where each step must be strictly smaller on both sides, and one box may appear several times in different turns.

## Key insight

A box is really up to three items, one per face. Once every face is its own item, a stack is a chain of items that each fit strictly inside the one below. Sort the items by base, and the best chain ending at each item is its own height plus the best chain under it.

## Questions that lead there

1. How many faces can one box lie on, and which side becomes the height on each?
2. When can one base sit on another? Do both sides have to be smaller, and does equal count?
3. Can the same box appear twice in one stack? What would it need to be turned to?
4. If every face were a separate item, what order would make it easy to see what can go under what?
5. For one item, how would you find the tallest stack that ends with it on top?
6. Once you have that for every item, how do you get the answer?

## Traps

- **Ignoring rotation.** Ask: could this box lie on a different face? Let them run `lone-box`.
- **Always standing on the largest face.** Ask whether the flattest face always gives the tallest stack. Let them run `square-stand`.
- **Allowing equal sides.** Ask whether a four by four base can sit on another four by four base. Let them run `duplicates-mix`.

## Prerequisites

- Sorting pairs and triples by a key.
- Longest chain dynamic programming over sorted items.
- Comparing two pairs on both coordinates at once.
