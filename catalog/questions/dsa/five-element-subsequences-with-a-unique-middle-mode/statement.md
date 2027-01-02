Given an integer array `nums`, count the subsequences of length 5 that have a unique middle mode.

To pick a subsequence, choose 5 positions in `nums` and read their values from left to right. Two subsequences are different when their positions differ, even if their values are the same.

The mode of a sequence is the value that appears most often in it. A subsequence has a unique middle mode when its middle element, the third of the five, appears strictly more often than every other value in it. A tie doesn't count.

The picture below shows two subsequences of the second example.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo `10^9 + 7`. Return 0 when no subsequence counts.

## Constraints

- `5 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`
