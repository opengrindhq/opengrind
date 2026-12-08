def min_difference(nums: list[int], queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        values = sorted(set(nums[l:r + 1]))
        best = -1
        for i in range(len(values) - 1):
            gap = values[i + 1] - values[i]
            if best == -1 or gap < best:
                best = gap
        answers.append(best)
    return answers
