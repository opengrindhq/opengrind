def find132pattern(nums: list[int]) -> bool:
    # Wrong on purpose: assumes the high value is always the largest value in the list.
    top = nums.index(max(nums))
    if top == 0:
        return False
    low = min(nums[:top])
    return any(low < nums[k] < nums[top] for k in range(top + 1, len(nums)))
