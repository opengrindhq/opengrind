def longest_shrinking_subsequence(nums: list[int]) -> int:
    # Wrong on purpose: the previous gap must be strictly bigger, so equal gaps are refused.
    top = 300
    best = [None] * (top + 1)
    answer = 1
    for w in nums:
        exact = [0] * (top + 1)
        for v in range(1, top + 1):
            row = best[v]
            if row is not None:
                g = abs(w - v)
                exact[g] = max(exact[g], row[g + 1] + 1)
        answer = max(answer, max(exact))
        fresh = [1] * (top + 1)
        running = 1
        for g in range(top, -1, -1):
            running = max(running, exact[g])
            fresh[g] = running
        best[w] = fresh if best[w] is None else [max(a, b) for a, b in zip(best[w], fresh)]
    return answer
