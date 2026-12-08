def count_sub_multisets(nums, l, r):
    # Wrong on purpose: every copy is treated as its own item, so equal copies are told apart and counted twice.
    MOD = 10**9 + 7
    total = sum(nums)
    ways = [0] * (total + 1)
    ways[0] = 1
    for x in nums:
        for s in range(total, x - 1, -1):
            ways[s] = (ways[s] + ways[s - x]) % MOD
    return sum(ways[l:r + 1]) % MOD
