def count_pairs_with_sum(nums: list[int], target: int) -> int:
    count = 0
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            pair_sum = nums[i] + nums[j]
            if pair_sum == target:
                count += 1
    return count
