def majority_element(nums: list[int]) -> list[int]:
    # Wrong on purpose: uses the threshold for more than half the list.
    return [v for v in set(nums) if 2 * nums.count(v) > len(nums)]
