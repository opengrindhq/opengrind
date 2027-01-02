You get `nums`, a list of positive integers. Values can repeat.

Split some of its positions between two sides, called `first` and `second`. Each side must get at least one position. No position can be on both sides, and any position can be left out.

Count the splits where the GCD of the values in `first` equals the GCD of the values in `second`. The GCD of a group is the largest integer that divides every value in it.

- Two splits are different when they use different positions, even if the values are the same.
- Order matters: swapping the two sides gives another split, and both count.

Return the count modulo 1000000007. If no split works, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i] <= 200`
