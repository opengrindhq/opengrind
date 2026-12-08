## Pattern

Combining several sorted lists into one, two at a time, pairing them in rounds.

## Key insight

Each chain is already sorted, so combining two chains is one pass that always takes the smaller front value. Pairing chains in rounds, rather than folding them in one at a time, means each value moves only about log n times instead of once per chain.

## Questions that lead there

1. Take two chains of one node each. How would you order their values?
2. Now take two sorted chains of several nodes. What is the first value of the result, and where does it come from?
3. After you combine two chains, what do you have? Can you treat it like any other chain?
4. With many chains, how many combinations do you need? Compare folding them in one at a time with pairing them up.
5. What happens to a value that waits through many one-at-a-time combinations?

## Traps

- **Reading chains one after another.** Ask: "Are the values of the first chain all smaller than the second chain's?" Let them run `chain-crossing`.
- **Assuming top-level nodes are in order.** Ask: "Does the order of the top-level nodes say anything about their values?" Let them run `unsorted-tops`.

## Prerequisites

- Walking linked lists through `next` and `child` pointers.
- Merging two sorted lists in one pass.
