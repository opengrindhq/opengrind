def largest_component_size(nums: list[int]) -> int:
    limit = max(nums) + 1
    # smallest prime factor of every value up to the limit
    smallest = list(range(limit))
    for d in range(2, int(limit ** 0.5) + 1):
        if smallest[d] == d:
            for m in range(d * d, limit, d):
                if smallest[m] == m:
                    smallest[m] = d

    parent = list(range(limit))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Join each number to each of its primes; numbers sharing a prime meet at that prime.
    for num in nums:
        x = num
        while x > 1:
            p = smallest[x]
            root_num, root_p = find(num), find(p)
            parent[root_num] = root_p
            while x % p == 0:
                x //= p

    counts: dict[int, int] = {}
    for num in nums:
        root = find(num)
        counts[root] = counts.get(root, 0) + 1
    return max(counts.values())
