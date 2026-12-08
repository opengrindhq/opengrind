def maximum_value_sum(nums: list[int], k: int, edges: list[list[int]]) -> int:
    best = 0
    for chosen in range(1 << len(edges)):
        values = list(nums)
        for i, (u, v) in enumerate(edges):
            if chosen >> i & 1:
                values[u] ^= k
                values[v] ^= k
        best = max(best, sum(values))
    return best
