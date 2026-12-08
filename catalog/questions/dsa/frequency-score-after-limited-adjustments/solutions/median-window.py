def max_frequency_score(nums: list[int], k: int) -> int:
    a = sorted(nums)
    n = len(a)
    prefix = [0] * (n + 1)
    for i, x in enumerate(a):
        prefix[i + 1] = prefix[i] + x
    best = 0
    left = 0
    for right in range(n):
        while True:
            # moving every value in a[left..right] to the middle one is the cheapest way to equalise them
            mid = (left + right) // 2
            target = a[mid]
            cost = (target * (mid - left) - (prefix[mid] - prefix[left])
                    + (prefix[right + 1] - prefix[mid + 1]) - target * (right - mid))
            if cost <= k:
                break
            left += 1
        best = max(best, right - left + 1)
    return best
