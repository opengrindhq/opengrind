def find_maximum_score(nums: list[int]) -> int:
    n = len(nums)
    best = [0] * n  # best[j]: the largest score for reaching index j
    for j in range(1, n):
        totals = []  # totals[i]: the score when the last jump goes from i to j
        start = 0  # the start with the largest total
        for i in range(j):
            totals.append(best[i] + (j - i) * nums[i])
            if totals[i] > totals[start]:
                start = i
        best[j] = totals[start]
    return best[n - 1]
