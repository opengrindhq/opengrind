def can_split_array(nums: list[int], m: int) -> bool:
    if len(nums) <= 2:
        return True
    for i in range(len(nums) - 1):
        pair_sum = nums[i] + nums[i + 1]
        if pair_sum >= m:
            return True
    return False
