def can_sort_with_gcd_swaps(nums: list[int]) -> bool:
    limit = max(nums) + 1
    # Smallest prime factor of every number up to the largest value.
    spf = list(range(limit))
    for i in range(2, int(limit ** 0.5) + 1):
        if spf[i] == i:
            for j in range(i * i, limit, i):
                if spf[j] == j:
                    spf[j] = i
    parent = list(range(limit))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Join each value's prime factors into one set. Values that share a factor then share a set.
    for v in nums:
        first = spf[v]
        x = v
        while x > 1:
            p = spf[x]
            root_p, root_first = find(p), find(first)
            parent[root_p] = root_first
            while x % p == 0:
                x //= p
    # Each position can be filled only by a value from its own set.
    order = sorted(nums)
    for original, target in zip(nums, order):
        group_now, group_goal = find(spf[original]), find(spf[target])
        if original != target and group_now != group_goal:
            return False
    return True
