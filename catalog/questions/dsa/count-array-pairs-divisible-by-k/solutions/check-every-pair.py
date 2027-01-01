def count_pairs(nums: list[int], k: int) -> int:
    n = len(nums)
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            product = nums[i] * nums[j]
            left_over = product % k
            if left_over == 0:
                total += 1
    return total
