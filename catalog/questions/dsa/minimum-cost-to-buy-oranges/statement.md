The packet at position `i` (counting from 0) holds `i + 1` kg of oranges, and its price is `cost[i]`. A price of -1 means that packet is not sold. Every sold packet type is available in an unlimited supply, so the same type can be bought many times.

Given `w`, return the lowest total price of packets whose weights add up to exactly `w` kg. Return -1 if no combination of sold packets weighs exactly `w` kg.

A price of 0 is a real price: that packet is free.

<figure data-figure="question"></figure>

## Constraints

- `1 <= cost.length <= 1000`
- `1 <= w <= 1000`
- `-1 <= cost[i] <= 1000000`
