def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    n = len(nums)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Positions whose values are within the limit can trade, so they go in one group.
    for i in range(n - 1):
        for j in range(i + 1, n):
            gap = abs(nums[i] - nums[j])
            if gap <= limit:
                parent[find(i)] = find(j)

    groups: dict[int, list[int]] = {}
    for pos in range(n):
        groups.setdefault(find(pos), []).append(pos)

    answer = list(nums)
    for positions in groups.values():
        values = sorted(nums[pos] for pos in positions)
        for pos, value in zip(positions, values):
            answer[pos] = value
    return answer
