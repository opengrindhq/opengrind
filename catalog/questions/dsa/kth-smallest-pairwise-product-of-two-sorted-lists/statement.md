You get two sorted integer lists, `nums1` and `nums2`, and an integer `k`.

Multiply every number of `nums1` by every number of `nums2`. Each pair of positions gives one product, so a value made by several pairs appears once for each of them.

Return the `k`-th smallest product, counting from 1.

The picture below shows the second example. Each cell holds one product.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums1.length, nums2.length <= 5 * 10^4`
- `-10^5 <= nums1[i], nums2[j] <= 10^5`
- `1 <= k <= nums1.length * nums2.length`
- `nums1` and `nums2` are sorted from smallest to largest, and either may repeat a number
- A product can be as large as `10^10`, so it needs a 64-bit integer
