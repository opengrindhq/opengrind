def range_sum(nums, n, left, right):
    # Wrong on purpose: the same walk as the sorted list, but the raw total is returned without the modulo.
    sums = []
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            sums.append(total)
    sums.sort()
    return sum(sums[left - 1:right])
