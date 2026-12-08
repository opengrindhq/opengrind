def majority_element(nums: list[int]) -> list[int]:
    return [v for v in set(nums) if 3 * nums.count(v) > len(nums)]
