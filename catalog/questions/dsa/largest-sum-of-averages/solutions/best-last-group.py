def largest_sum_of_averages(nums: list[int], k: int) -> float:
    n = len(nums)
    # prefix[i]: the sum of the first i elements, so any run's sum is one subtraction.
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
        fewer = best  # the same scores with one group fewer
        best = [neg] * (n + 1)
        earliest = groups - 1  # every group before the last needs an element
        for i in range(groups, n + 1):
            for j in range(earliest, i):
                # The last group is nums[j..i-1].
                before = fewer[j]
                average = (prefix[i] - prefix[j]) / (i - j)
                score = before + average
                best[i] = max(best[i], score)
    return best[n]
