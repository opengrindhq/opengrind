def longest_shrinking_subsequence(nums: list[int]) -> int:
    top = max(nums)
    # best[v][g]: longest chain ending on value v that can take a next gap of g,
    # so its last gap is at least g. Only values already seen have a row.
    best = {}
    answer = 1
    for w in nums:
        # exact[g]: longest chain ending at this pick whose last gap is exactly g.
        exact = [0] * (top + 1)
        for v, row in best.items():
            gap = abs(w - v)
            length = row[gap] + 1
            exact[gap] = max(exact[gap], length)
        fresh = [1] * (top + 1)  # this pick alone takes any gap
        for g in range(top - 1, -1, -1):  # no gap is larger than top - 1
            fresh[g] = max(fresh[g + 1], exact[g])
        best[w] = fresh if w not in best else [max(a, b) for a, b in zip(best[w], fresh)]
        longest = best[w][0]  # every chain can take a gap of 0
        answer = max(answer, longest)
    return answer
