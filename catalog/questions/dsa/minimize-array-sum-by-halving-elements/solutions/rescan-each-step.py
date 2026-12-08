def min_sum_after_halving(nums: list[int], k: int) -> int:
    nums = list(nums)
    for _ in range(k):
        i = max(range(len(nums)), key=lambda j: nums[j])
        if nums[i] == 0:
            break
        nums[i] //= 2
    return sum(nums)
