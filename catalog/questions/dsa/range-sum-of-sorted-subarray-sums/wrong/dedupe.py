def range_sum(nums, n, left, right):
    # Wrong on purpose: keeps each different sum once, so repeated sums lose their positions.
    sums = set()
    for i in range(n):
        total = 0
        for j in range(i, n):
            total += nums[j]
            sums.add(total)
    ordered = sorted(sums)
    return sum(ordered[left - 1:right]) % (10**9 + 7)
