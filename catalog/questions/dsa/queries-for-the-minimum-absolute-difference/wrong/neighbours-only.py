def min_difference(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: only neighbours in the original order are compared, never values further apart.
    answers = []
    for l, r in queries:
        best = -1
        for i in range(l, r):
            if nums[i] != nums[i + 1]:
                gap = abs(nums[i] - nums[i + 1])
                if best == -1 or gap < best:
                    best = gap
        answers.append(best)
    return answers
