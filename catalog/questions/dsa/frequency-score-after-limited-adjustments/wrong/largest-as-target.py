def max_frequency_score(nums: list[int], k: int) -> int:
    # Wrong on purpose: lifts every value in the window to the largest value in it,
    # instead of to the middle one.
    a = sorted(nums)
    n = len(a)
    prefix = [0] * (n + 1)
    for i, x in enumerate(a):
        prefix[i + 1] = prefix[i] + x
    best = 0
    left = 0
    for right in range(n):
        while True:
            target = a[right]
            size = right - left + 1
            cost = target * size - (prefix[right + 1] - prefix[left])
            if cost <= k:
                break
            left += 1
        best = max(best, size)
    return best
