Given an integer array `nums`, count the subsequences of length 5 that have a unique middle mode.

A subsequence is picked by choosing 5 positions in `nums`, in increasing order. Two subsequences count as different when their positions differ, even if their values are the same.

The mode of a sequence is the value that appears most often in it. A sequence has a unique middle mode when its middle element, the third one (position 2, counting from 0), appears strictly more often than any other value in the sequence.

Return the count modulo `10^9 + 7`.

## Constraints

- `5 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`
