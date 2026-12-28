def sum_imbalance_numbers(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for start in range(n):
        for end in range(start, n):
            ordered = sorted(nums[start:end + 1])
            jumps = [b - a for a, b in zip(ordered, ordered[1:])]
            gaps = sum(1 for jump in jumps if jump > 1)
            total += gaps
    return total
