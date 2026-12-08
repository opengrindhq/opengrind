## Pattern

Sort values into groups by a key, then check that paired groups have matching sizes.

## Key insight

Two values can share a pair only if their leftovers after dividing by k add up to a multiple of k. So every group of leftovers needs a partner group of the same size. A group that is its own partner has to split into pairs by itself, so its size must be even.

## Questions that lead there

1. Pick two values whose sum is a multiple of k. What can you say about what each one leaves when you divide by k?
2. Which leftovers can never end up together in a pair?
3. If you count the values in each leftover group, what must be true of group 1 and group 4 when k is 5?
4. Which group can only pair with itself? What does that force on its size?
5. Does the order of the list matter to the answer?

## Traps

- **Forgetting the self-partner.** Ask: "Which leftover can pair with itself, and what does that need?" Let them run `half-remainder-odd`.
- **Pairing neighbours.** Ask: "Must the first value pair with the second?" Let them run `pairs-across-list`.
- **Negative values.** Ask: "What does -3 leave when you divide by 4?" Let them run `mixed-signs`.

## Prerequisites

- Counting values with an array or a map.
- Modular arithmetic, including negative numbers.
