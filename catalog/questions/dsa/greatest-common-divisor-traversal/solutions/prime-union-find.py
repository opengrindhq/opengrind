def can_traverse_all_pairs(nums):
    if len(nums) == 1:
        return True
    if 1 in nums:
        return False
    top = max(nums)
    # Smallest prime factor of every number up to the largest value.
    smallest = list(range(top + 1))
    for p in range(2, int(top ** 0.5) + 1):
        if smallest[p] == p:
            for m in range(p * p, top + 1, p):
                if smallest[m] == m:
                    smallest[m] = p

    parent = list(range(top + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Two values that share a prime both join that prime, so they end up in one set.
    for v in nums:
        x = v
        while x > 1:
            p = smallest[x]
            parent[find(v)] = find(p)
            while x % p == 0:
                x //= p

    root = find(nums[0])
    return all(find(v) == root for v in nums)
