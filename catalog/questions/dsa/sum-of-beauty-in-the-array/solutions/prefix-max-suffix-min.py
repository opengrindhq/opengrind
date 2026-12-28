def sum_of_beauties(nums):
    n = len(nums)
    # largest[i] is the largest value before index i. Slot 0 is never used.
    largest = [0] * n
    high = nums[0]
    for i in range(n):
        largest[i] = high
        high = max(high, nums[i])
    # smallest[j] is the smallest value after index j. The last slot is never used.
    smallest = [0] * n
    low = nums[-1]
    for j in range(n - 1, -1, -1):
        smallest[j] = low
        low = min(low, nums[j])

    total = 0
    for k in range(1, n - 1):
        x = nums[k]
        score = 0
        if largest[k] < x < smallest[k]:
            score = 2
        elif nums[k - 1] < x < nums[k + 1]:
            score = 1
        total += score
    return total
