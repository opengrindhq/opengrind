Here is a row of `n` whole numbers called `weight`. Each number is how heavy one parcel is, and the parcels keep their order.

A block is any unbroken stretch of neighbouring values from the row. You may choose several blocks, but no position in the row can belong to two chosen blocks. A block counts only when its final value is smaller than the biggest value inside that block.

Return the greatest number of counted blocks you can choose.

## Constraints

- `1 <= weight.length <= 10^5`
- `0 <= weight[i] <= 10^9`
