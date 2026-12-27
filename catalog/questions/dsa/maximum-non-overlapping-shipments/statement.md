Parcels stand in a row. `weight[i]` is the weight of the parcel at position `i`.

A shipment is a contiguous subarray: one or more parcels next to each other, in the order they stand. It is valid when its last parcel is strictly lighter than its heaviest parcel.

<figure data-figure="question"></figure>

Choose valid shipments so that no parcel is in two of them. Some parcels may be left out. Return the largest number of shipments you can choose, or 0 if none is valid.

## Constraints

- `1 <= weight.length <= 10^5`
- `0 <= weight[i] <= 10^9`
