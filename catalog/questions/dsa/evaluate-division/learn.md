## Pattern

Chains of known ratios. To answer a query, walk from one name to another through the equations, multiplying as you go.

## Key insight

Every equation also gives its reverse, so the facts form a network that can be walked in both directions. Each step multiplies in one ratio, so the walk carries the ratio from the starting name to the name it is on.

## Questions that lead there

1. For `a / c`, what would make the answer known? Which equations mention `a`?
2. If `a / b` is given, what do you know about `b / a`?
3. How do you connect `a` to `c` when no single equation does?
4. As you move from one name to the next, how does the ratio change?
5. What should happen when a walk reaches a name you have already seen?
6. How can you tell that a name never appeared in any equation?

## Traps

- **Reading each equation one way only.** Ask: "What is the reverse of this ratio?" Let them run `reverse-query-trap`.
- **Answering 1.0 for every name divided by itself.** Ask: "Does the input mention this name at all?" Let them run `unknown-self-trap`.
- **Using only direct equations.** Ask: "What does a query need when no single equation names both of its names?" Let them run `two-hop-chain`.

## Prerequisites

- Graphs, and a search that visits each node once.
- Multiplying ratios and taking reciprocals.
