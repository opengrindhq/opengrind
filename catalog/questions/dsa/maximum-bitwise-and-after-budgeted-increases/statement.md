You get a list of integers `capacities`, a number `deployment_size` and a number `budget`.

First, raise some of the capacities. Each raise adds a whole number to one capacity, and all the raises together may add at most `budget`. You don't have to spend all of it, or raise anything.

Then choose exactly `deployment_size` of the capacities. Return the largest bitwise AND the chosen ones can have. The bitwise AND of a group keeps only the bits that are set in every number of the group. The AND of one number is the number itself.

Capacities can repeat. Two equal capacities at different positions count as two.

<figure data-figure="question"></figure>

## Constraints

- `1 <= deployment_size <= capacities.length <= 2000`
- `0 <= capacities[i] <= 10^9`
- `0 <= budget <= 10^9`
