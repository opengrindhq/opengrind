A row of houses stands in a line, numbered from 0. The distance between each pair of neighbouring houses is 1 unit, so the distance between houses i and j is the absolute difference of their numbers.

Each house holds an amount of money. A positive amount is white money, and the house can receive up to that many units of black money. A negative amount is black money that must be moved. A zero house holds nothing.

Moving one unit of black money from one house to another costs the distance between the two houses. Every unit of black money must end up in a white house, and no white house may take more than its amount. The total black money equals the total white capacity, so all of it can be moved.

Return the minimum total cost of moving all the black money into white houses.

## Constraints

- `2 <= houses.length <= 10^5`
- `-10^4 <= houses[i] <= 10^4`
- The sum of the negative values is exactly the negative of the sum of the positive values.
