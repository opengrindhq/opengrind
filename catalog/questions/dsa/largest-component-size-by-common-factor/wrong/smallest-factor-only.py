def largest_component_size(nums: list[int]) -> int:
    # Joins each number only to its smallest prime factor.
    parent: dict[int, int] = {}

    def find(x: int) -> int:
        parent.setdefault(x, x)
        while parent[x] != x:
            x = parent[x]
        return x

    for num in nums:
        if num == 1:
            continue
        p = num
        for d in range(2, int(num ** 0.5) + 1):
            if num % d == 0:
                p = d
                break
        parent[find(num)] = find(p)

    counts: dict[int, int] = {}
    for num in nums:
        root = find(num)
        counts[root] = counts.get(root, 0) + 1
    return max(counts.values())
