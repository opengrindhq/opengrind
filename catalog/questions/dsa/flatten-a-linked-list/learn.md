## Pattern

Merge many sorted chains in rounds of pairs, so that each value is handled only a few times. This is divide and conquer, worked from the bottom up.

## Key insight

The smallest value left in two sorted chains is always at one of their two fronts, so joining them is one walk. The result is a sorted chain again. Joining neighbours in rounds puts each node in at most one join a round, and there are only about log n rounds for n chains.

## Questions that lead there

1. Show `question`. What do we know about the order inside one row? And between two rows?
2. Could we read one chain after another? Try it on the chains 5, 7, 8 and 6.
3. Take only two chains. Which nodes do you compare to find the smallest value? Show `two-chains`, then step through it.
4. What happens to the rest of a chain when the other one runs out? Look at the last step.
5. Joining two sorted chains gives you what? Can you use it like any other chain?
6. Now there are many chains. If you join them one at a time into one growing chain, how often is an early node walked again?
7. How could each node take part in fewer joins? Show `rounds`, and step through the first round.
8. What happens to the chain with no partner?
9. How many rounds until one chain is left? Step through the rest, and count the levels.

## Traps

- **Reading chains one after another.** Ask: "Are all the values of the first chain smaller than the second chain's?" Let them run `chain-crossing`.
- **Assuming the top-level nodes are in order.** Ask: "Does the order of the top-level nodes say anything about their values?" Let them run `unsorted-tops`.
- **Dropping the rest of a chain.** Ask what is left over when one chain runs out. Let them run `two-chains`.
- **Leaving out the chain with no partner.** Ask: "Five chains make two pairs. Where does the fifth go?" Let them run `example-4`.

## Prerequisites

- Walking a linked list, and changing a node's link.
- Walking two sorted lists side by side.
- Counting how many times a number can be halved before it reaches one.
