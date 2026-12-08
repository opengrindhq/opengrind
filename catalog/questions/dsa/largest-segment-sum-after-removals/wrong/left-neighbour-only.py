def maximum_segment_sum(nums: list[int], remove_queries: list[int]) -> list[int]:
    # Wrong on purpose: a returning element joins only the present neighbour on its left.
    n = len(nums)
    parent = list(range(n))
    total = [0] * n
    present = [False] * n

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    answer = [0] * n
    best = 0
    for i in range(n - 1, -1, -1):
        answer[i] = best
        j = remove_queries[i]
        present[j] = True
        total[j] = nums[j]
        best = max(best, nums[j])
        if j - 1 >= 0 and present[j - 1]:
            a, b = find(j), find(j - 1)
            if a != b:
                merged = total[a] + total[b]
                parent[a] = b
                total[b] = merged
                best = max(best, merged)
    return answer
