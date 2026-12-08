def range_sum(nums, n, left, right):
    sums = []
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            sums.append(total)
    sums.sort()
    return sum(sums[left - 1:right]) % (10**9 + 7)
