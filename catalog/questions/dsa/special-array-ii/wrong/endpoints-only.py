def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: compares only the two ends of each range.
    return [left == right or (nums[left] - nums[right]) % 2 == 1 for left, right in queries]
