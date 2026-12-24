from math import gcd


def largest_component_size(nums: list[int]) -> int:
    n = len(nums)
    parent = list(range(n))

    def find(i: int) -> int:
        while parent[i] != i:
            i = parent[i]
        return i

    for i in range(n - 1):
        for j in range(i + 1, n):
            shared = gcd(nums[i], nums[j])
            if shared > 1:
                root_i, root_j = find(i), find(j)
                parent[root_i] = root_j

    sizes: dict[int, int] = {}
    for k in range(n):
        root = find(k)
        sizes[root] = sizes.get(root, 0) + 1
    return max(sizes.values())
