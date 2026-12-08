def sum_imbalance_numbers(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i, n):
            ordered = sorted(nums[i:j + 1])
            total += sum(1 for a, b in zip(ordered, ordered[1:]) if b - a > 1)
    return total
