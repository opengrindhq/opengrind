def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    n = len(nums)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Positions whose values are within the limit can trade places, so join them.
    for i in range(n):
        for j in range(i + 1, n):
            if abs(nums[i] - nums[j]) <= limit:
                parent[find(i)] = find(j)

    groups: dict[int, list[int]] = {}
    for i in range(n):
        groups.setdefault(find(i), []).append(i)

    answer = list(nums)
    for members in groups.values():
        values = sorted(nums[i] for i in members)
        for pos, value in zip(sorted(members), values):
            answer[pos] = value
    return answer
