def max_sum_of_three_subarrays(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: on the left side, a tie keeps the later start.
    n = len(nums)
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    sums = [prefix[i + k] - prefix[i] for i in range(n - k + 1)]
    m = len(sums)

    left = [0] * m
    best = 0
    for i in range(m):
        if sums[i] >= sums[best]:
            best = i
        left[i] = best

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
