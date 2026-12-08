Given a list of integers `nums`, a window size `size`, and a count `top`, look at every run of `size` consecutive values in `nums`, starting from the first value. For each run, collect its `top` largest values and list them from largest to smallest. Equal values count separately, so a run holding two 9s with `top` 2 lists both. Return one list for each run, in the order the runs appear.

## Constraints

- `1 <= size <= nums.length <= 10^5`
- `1 <= top <= size`
- `top <= 50`
- `-10^4 <= nums[i] <= 10^4`
