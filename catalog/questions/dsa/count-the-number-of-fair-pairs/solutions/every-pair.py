def count_fair_pairs(nums: list[int], lower: int, upper: int) -> int:
    total = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            pair_sum = nums[i] + nums[j]
            if lower <= pair_sum <= upper:
                total += 1
    return total
