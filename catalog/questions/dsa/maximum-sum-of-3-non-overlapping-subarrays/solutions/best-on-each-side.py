def max_sum_of_three_subarrays(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)

    # sums[i]: the sum of the window that starts at i.
    m = n - k + 1
    sums = []
    for i in range(m):
        window_sum = prefix[i + k] - prefix[i]
        sums.append(window_sum)

    # left[i]: the earliest start of the best window that starts at or before i.
    left = [0] * m
    best = 0
    for i in range(m):
        if sums[i] > sums[best]:
            best = i
        left[i] = best

    # right[i]: the earliest start of the best window that starts at or after i.
    right = [0] * m
    best = m - 1
    for i in range(m - 1, -1, -1):
        if sums[i] >= sums[best]:
            best = i
        right[i] = best

    answer = []
    best_total = -1
    for b in range(k, m - k):
        a, c = left[b - k], right[b + k]
        total = sums[a] + sums[b] + sums[c]
        if total > best_total:
            best_total = total
            answer = [a, b, c]
    return answer
