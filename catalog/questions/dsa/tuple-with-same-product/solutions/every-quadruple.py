def tuple_same_product(nums):
    n = len(nums)
    count = 0
    for a in range(n):
        for b in range(n):
            for c in range(n):
                for d in range(n):
                    # The four positions must all be different.
                    if len({a, b, c, d}) == 4 and nums[a] * nums[b] == nums[c] * nums[d]:
                        count += 1
    return count
