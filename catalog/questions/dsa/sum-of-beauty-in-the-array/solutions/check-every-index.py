def sum_of_beauties(nums):
    n = len(nums)
    total = 0
    for i in range(1, n - 1):
        x = nums[i]
        if all(nums[j] < x for j in range(i)) and all(x < nums[k] for k in range(i + 1, n)):
            total += 2
        elif nums[i - 1] < x < nums[i + 1]:
            total += 1
    return total
