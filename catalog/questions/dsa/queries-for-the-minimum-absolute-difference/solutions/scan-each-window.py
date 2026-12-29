def min_difference(nums: list[int], queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        values = sorted(set(nums[l:r + 1]))  # each different value once, in order
        best = -1
        for i in range(len(values) - 1):
            low, high = values[i], values[i + 1]
            gap = high - low
            if best == -1 or gap < best:
                best = gap
        answers.append(best)
    return answers
