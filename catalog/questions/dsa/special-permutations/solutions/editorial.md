## Try every ordering

A number that fits now can leave the rest with no way to finish. So we can't build one good row and stop. We have to count them all.

The simplest way is to write out every ordering and check its neighbours. A pair passes when either number is a multiple of the other. The picture below does this for the first example. Watch which pair keeps failing.

<figure data-figure="every-ordering"></figure>

This is correct, because no ordering is skipped. But 14 numbers have about 87 billion orderings. That is O(n! × n) time and O(n) space, which is too slow.

## Bitmask dynamic programming

Build an ordering from left to right. The picture below takes the numbers 10, 20, 5 and 15. It shows two orderings with three numbers placed.

<figure data-figure="same-finish"></figure>

Only the last number gets a new neighbour, so it alone decides what fits next. What is left to place depends on which numbers are used. **So two orderings with the same used numbers and the same last number can finish in exactly the same ways.** We don't need the orderings themselves, only how many there are.

Keep one count for each pair: the set of used numbers, and the number placed last. In the picture below, each row is a set and each column is the last number. Watch for two orderings landing in one box, and for that box moving on in a single step.

<figure data-figure="used-and-last"></figure>

The last row has every number used. Its counts add up to 4, the answer. Two orderings start with 15 and two end with it.

### A set as a number

The code stores each set as one number, called a bitmask. Bit `i` is 1 when the number at position `i` is used. The 10 and the 20 are at positions 0 and 1, so their set is `0011` in binary, which is the number 3.

- `mask & (1 << nxt)` is not zero when a number is already used.
- `mask | (1 << nxt)` adds a number to the set.

### Why it's correct

Adding a number always makes the set's number larger. So when the loop reaches a set, every ordering that leads to it has already been counted.

Each ordering is built in only one way, from left to right. So it is counted once, in one box. Solving each small case once and building on it is called dynamic programming.

### Traps

- **Allowing only larger multiples next.** On `two-divisible`, the numbers 5 and 10, that returns 1. The ordering 10, 5 is special too, so the answer is 2.
- **Remembering the set but not the last number.** Then a number may join if it fits beside any used number. On `tail-trap` that returns 4, but the answer is 2.
- **Forgetting the remainder.** On `powers-fourteen` every ordering works. The full count, about 87 billion, doesn't fit in 32 bits.

### Cost

There are `2^n` sets and `n` last numbers. Each box tries up to `n` next numbers. That is O(2^n × n²) time and O(2^n × n) space. For 14 numbers it is at most about 3.2 million steps.
