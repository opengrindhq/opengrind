def find_pivot_element(nums: list[int]) -> int:
    # Wrong on purpose: checks the whole left side but only the next element on the right.
    left_max = float('-inf')
    for i, x in enumerate(nums):
        right_ok = i + 1 == len(nums) or x < nums[i + 1]
        if x > left_max and right_ok:
            return i
        left_max = max(left_max, x)
    return -1
