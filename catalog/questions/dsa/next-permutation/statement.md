You are given a list of integers, `nums`. Rearrange its values into the next arrangement.

<figure data-figure="question"></figure>

The next arrangement is the smallest one that is larger than the list as given. Compare two arrangements from left to right, as words are ordered in a dictionary: the first place where they differ decides.

If no arrangement is larger, rearrange the values into the smallest one, which is sorted from smallest to largest.

Values may repeat. Swapping two equal values does not make a new arrangement.

Change `nums` in place and return nothing. Use only a fixed amount of extra memory.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
