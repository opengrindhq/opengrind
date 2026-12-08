## Pattern

Pairs of neighbours in a chain, extended one step at a time: the length of a chain that ends with a pair is one more than the length of the chain that ends with the pair before it.

## Key insight

In a chain, the value before the last two is fixed: it is the last value minus the one before it. So a chain that ends with a pair of values can only have grown from one earlier pair. Since the list is sorted, that earlier value has a single position, and you can find it at once.

## Questions that lead there

1. Given two values in a chain, what must the next value be?
2. Given the last two values of a chain, what must the value before them have been?
3. Does that earlier value have to sit in the list, and where?
4. If you know how long the chain is up to that earlier pair, how long is it up to the new pair?
5. Which pairs can you fill in, so that every pair you need is already filled in?

## Traps

- **A pair is already a chain.** Ask: "Does a pair with nothing before it make an answer?" Let them run `no-chain-two`.
- **Neighbours only.** Ask: "Must the values of a chain sit next to each other?" Let them run `skip-a-value`.

## Prerequisites

- Arrays and index lookups in a hash table.
- Filling a two-dimensional table in an order where earlier entries are ready.
