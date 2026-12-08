def sum_of_beauties(nums):
    n = len(nums)
    # largest[i] is the largest value before index i.
    largest = [0] * n
    best = nums[0]
    for i in range(n):
        largest[i] = best
        best = max(best, nums[i])
    # smallest[i] is the smallest value after index i.
    smallest = [0] * n
    best = nums[-1]
    for i in range(n - 1, -1, -1):
        smallest[i] = best
        best = min(best, nums[i])

    total = 0
    for i in range(1, n - 1):
        x = nums[i]
        if largest[i] < x < smallest[i]:
            total += 2
        elif nums[i - 1] < x < nums[i + 1]:
            total += 1
    return total
