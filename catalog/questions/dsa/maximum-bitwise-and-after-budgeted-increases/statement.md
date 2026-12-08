Given a list of capacities, a number deployment_size, and a number budget, first raise some capacities. You may raise any capacities by whole, non-negative amounts, and the total of all raises must be at most budget. Then choose exactly deployment_size capacities from the list. Return the largest possible bitwise AND of the chosen capacities, after the raises. The bitwise AND of a group keeps only the bits that are set in every value of the group.

## Constraints

- `1 <= deployment_size <= capacities.length <= 2000`
- `0 <= capacities[i] <= 10^9`
- `0 <= budget <= 10^9`
