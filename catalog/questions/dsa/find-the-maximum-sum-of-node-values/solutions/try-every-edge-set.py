def maximum_value_sum(nums: list[int], k: int, edges: list[list[int]]) -> int:
    best = 0
    for chosen in range(1 << len(edges)):
        # Bit i of chosen says whether edge i is used.
        used = [edge for i, edge in enumerate(edges) if chosen >> i & 1]
        values = list(nums)
        for u, v in used:
            values[u] ^= k
            values[v] ^= k
        total = sum(values)
        best = max(best, total)
    return best
