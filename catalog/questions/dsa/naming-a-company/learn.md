## Pattern

Group the items by a shared key, then count valid pairs between groups, excluding the pairs that collide.

## Key insight

Swapping first letters only changes two words. A pair of ideas with different first letters fails only when one of the swapped words is already in the list, which happens exactly when the two groups share a tail. So each pair of letters reduces to two counts that multiply.

## Questions that lead there

1. What do the swapped words look like, and which parts of them are unchanged?
2. When does a swap fail? What must already be in the list?
3. If two ideas share the same tail, what happens when their first letters swap?
4. How can you group the ideas so that each pair of groups can be counted quickly?
5. For two groups, how many tails are free to use on each side?
6. Does the order of the pair matter, and can the total be larger than 2^31?

## Traps

- **Ignoring collisions.** Let them run `shared-tail`, where every swap lands on a listed word.
- **Checking only one swapped word.** Let them run `one-side-trap`, where one swap is free and the other is taken.
- **Using a 32-bit total.** The `large-spread-tails` test passes the signed 32-bit limit, so ask what type the answer needs.

## Prerequisites

- Hash sets and hash lookups.
- Counting pairs of groups with a multiplication.
