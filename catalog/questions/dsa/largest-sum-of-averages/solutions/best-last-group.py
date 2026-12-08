def largest_sum_of_averages(nums: list[int], k: int) -> float:
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + x
    # best[i]: the best score for the first i elements, with the current number of groups.
    neg = float("-inf")
    best = [neg] * (n + 1)
    for i in range(1, n + 1):
        best[i] = prefix[i] / i
    # Splitting a group never lowers the score, so using exactly k groups gives the best cut.
    for groups in range(2, k + 1):
        new = [neg] * (n + 1)
        for i in range(groups, n + 1):
            new[i] = max(best[j] + (prefix[i] - prefix[j]) / (i - j) for j in range(groups - 1, i))
        best = new
    return best[n]
