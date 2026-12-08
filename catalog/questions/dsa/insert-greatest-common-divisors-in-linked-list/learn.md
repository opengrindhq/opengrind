## Pattern

A pass over a list where each step needs a small calculation on two neighbouring values.

## Key insight

The greatest common divisor of two numbers does not change if the larger one is replaced by its remainder after division by the smaller one. Repeating that shrinks the pair quickly, and when one number reaches zero the other is the answer. Each new node is then spliced in between the pair it came from.

## Questions that lead there

1. For a list of three nodes, how many new nodes are inserted, and where?
2. If you insert a node after a node, what does the link of the new node need to point to?
3. Can you find a common divisor of 12 and 8 without trying every number from 12 down? What do you get when you divide 12 by 8?
4. If two numbers have a common divisor d, does the remainder of one divided by the other still share d?
5. What happens to the pair when the remainder is zero?
6. Why is it safe to keep walking the list while changing the links?

## Traps

- **Taking only one remainder step.** Ask: "Does one division always leave the divisor?" Let them run `euclid-trap`.
- **Using the smaller value.** Ask: "Is the smaller of two numbers always a divisor of the larger?" Let them run `two-nodes`.

## Prerequisites

- Walking a linked list and changing its links.
- Division with remainders.
- Greatest common divisors.
