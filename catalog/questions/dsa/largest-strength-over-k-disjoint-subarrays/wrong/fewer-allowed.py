def maximum_strength(nums, k):
    NEG = float("-inf")
    weight = [0] + [(k - j + 1) if j % 2 == 1 else -(k - j + 1) for j in range(1, k + 1)]
    finished = [NEG] * (k + 1)
    still_open = [NEG] * (k + 1)
    finished[0] = 0
    for x in nums:
        for j in range(k, 0, -1):
            start = still_open[j] if still_open[j] > finished[j - 1] else finished[j - 1]
            if start > NEG:
                still_open[j] = start + weight[j] * x
            if still_open[j] > finished[j]:
                finished[j] = still_open[j]
    return max(finished[1:])
