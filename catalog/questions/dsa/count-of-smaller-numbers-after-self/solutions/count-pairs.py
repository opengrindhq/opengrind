def count_smaller(nums: list[int]) -> list[int]:
    n = len(nums)
    counts = []
    for i in range(n):
        smaller = 0
        for j in range(i + 1, n):
            later = nums[j]
            if later < nums[i]:
                smaller += 1
        counts.append(smaller)
    return counts
