def sum_of_beauties(nums):
    n = len(nums)
    total = 0
    for i in range(1, n - 1):
        x = nums[i]
        above_before = all(nums[j] < x for j in range(i))
        below_after = above_before and all(x < nums[j] for j in range(i + 1, n))
        score = 0
        if above_before and below_after:
            score = 2
        elif nums[i - 1] < x < nums[i + 1]:
            score = 1
        total += score
    return total
