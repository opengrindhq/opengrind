The dot product of two vectors of the same length is found by multiplying the two numbers at each position and adding up the products.

Write a class `SparseVector` for a vector that is mostly zeros:

- `SparseVector(nums)` takes the vector as a list of integers.
- `dot_product(vec)` takes another vector of the same length, also as a plain list. It returns the dot product of `nums` and `vec`.

The space the object takes must depend on how many of the numbers in `nums` are nonzero, not on its length.

`vec` can hold any number of zeros. Either vector can also be all zeros, or have none. `dot_product` may be called several times on the same object, each time with a new `vec`.

The picture below shows the two vectors of the first example. The answer for them is 12.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `vec.length == nums.length`
- `0 <= nums[i], vec[i] <= 100`
