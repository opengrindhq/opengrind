Build a class `SparseVector` for a vector that is mostly zeros.

The constructor receives `nums`, the vector. The method `dot_product` receives `vec`, another vector of the same length, given as a plain list. It returns the dot product: the sum of `nums[i]` times `vec[i]` over all positions `i`.

Store the vector so that the space it takes depends on how many of its entries are nonzero, not on its full length. The method may be called several times on the same object.

## Constraints
- `nums.length == vec.length`
- `1 <= nums.length <= 10^5`
- `0 <= nums[i], vec[i] <= 100`
