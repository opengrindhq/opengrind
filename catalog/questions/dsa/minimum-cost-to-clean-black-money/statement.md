Houses stand in a row, numbered from 0. Neighbours are 1 apart, so houses `i` and `j` are `|i - j|` apart. `houses[i]` is the money at house `i`:

- A positive number is white money. It is a white house, with room for that many units of black money.
- A negative number is black money. All of it must be moved to white houses.
- Zero means the house has no black money and no room.

<figure data-figure="question"></figure>

Moving one unit of black money costs the distance between the two houses. You may split a house's black money between several white houses. A white house can't take more than its room.

The black money and the room add up to the same amount, so everything fits exactly.

Return the smallest total cost of moving all the black money into white houses.

## Constraints

- `2 <= houses.length <= 10^5`
- `-10^4 <= houses[i] <= 10^4`
- `houses` adds up to 0.
