Given an array `nums` of integers, count its inversions. An inversion is a pair of positions `i < j` where `nums[i] > nums[j]`: the earlier value is greater than the later one. Return the number of inversions.

Values can repeat. Two equal values never form an inversion. The two positions don't have to be next to each other.

<figure data-figure="question"></figure>

The count can be larger than a 32-bit integer can hold.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^5 <= nums[i] <= 10^5`
