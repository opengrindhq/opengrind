def count_smaller(nums: list[int]) -> list[int]:
    n = len(nums)
    counts = []
    for i in range(n):
        counts.append(sum(1 for j in range(i + 1, n) if nums[j] < nums[i]))
    return counts
