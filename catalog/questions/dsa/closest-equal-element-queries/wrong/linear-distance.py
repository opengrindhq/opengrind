def solve_queries(nums: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: the distance is the plain gap between indices, so the wrap-around from the last index to the first is never used.
    answers = []
    for q in queries:
        best = -1
        for j in range(len(nums)):
            if j != q and nums[j] == nums[q]:
                gap = abs(j - q)
                if best == -1 or gap < best:
                    best = gap
        answers.append(best)
    return answers
