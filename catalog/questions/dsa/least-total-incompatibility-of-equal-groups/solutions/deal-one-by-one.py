def minimum_incompatibility(nums, k):
    n = len(nums)
    size = n // k
    INF = float("inf")
    groups = [[] for _ in range(k)]

    def deal(i):
        # The least total over every way to deal out nums[i:], with the values before it already in groups.
        if i == n:
            total = sum(max(group) - min(group) for group in groups)
            return total
        least = INF
        for group in groups:
            if len(group) < size and nums[i] not in group:
                group.append(nums[i])
                least = min(least, deal(i + 1))
                group.pop()
        return least

    answer = deal(0)
    return answer if answer < INF else -1
