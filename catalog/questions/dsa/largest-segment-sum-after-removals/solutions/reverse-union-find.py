def maximum_segment_sum(nums: list[int], remove_queries: list[int]) -> list[int]:
    n = len(nums)
    parent = list(range(n))
    total = [0] * n  # the sum of a group, kept at its root
    present = [False] * n

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    answer = [0] * n
    best = 0
    for i in range(n - 1, -1, -1):
        # Before query i is undone, the present elements are exactly the ones removed after it.
        answer[i] = best
        j = remove_queries[i]
        present[j] = True
        total[j] = nums[j]
        best = max(best, nums[j])
        for k in (j - 1, j + 1):
            if 0 <= k < n and present[k]:
                a, b = find(j), find(k)
                if a != b:
                    merged = total[a] + total[b]
                    parent[a] = b
                    total[b] = merged
                    best = max(best, merged)
    return answer
