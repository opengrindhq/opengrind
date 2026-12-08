def can_traverse_all_pairs(nums):
    # Wrong on purpose: joins each value only to its smallest prime factor, so links through its other primes are lost.
    if len(nums) == 1:
        return True
    parent = {}

    def find(x):
        parent.setdefault(x, x)
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for v in nums:
        if v == 1:
            return False
        p = 2
        while v % p:
            p += 1
        parent[find(v)] = find(("p", p))
    root = find(nums[0])
    return all(find(v) == root for v in nums)
