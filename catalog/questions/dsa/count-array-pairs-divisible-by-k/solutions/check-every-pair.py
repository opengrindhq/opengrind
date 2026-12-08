def count_pairs(nums: list[int], k: int) -> int:
    n = len(nums)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if (nums[i] * nums[j]) % k == 0:
                count += 1
    return count
