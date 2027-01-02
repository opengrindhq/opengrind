def max_frequency_score(nums: list[int], k: int) -> int:
    a = sorted(nums)
    n = len(a)
    prefix = [0] * (n + 1)  # prefix[i] is the sum of the first i values
    for i, x in enumerate(a):
        prefix[i + 1] = prefix[i] + x
    best = 0
    left = 0
    for right in range(n):
        while True:
            # moving every value in a[left..right] to the middle one is the cheapest way to equalise them
            size = right - left + 1
            mid = (left + right) // 2
            target = a[mid]
            before = mid - left
            after = right - mid
            # what the values before and after the middle add up to
            low = prefix[mid] - prefix[left]
            high = prefix[right + 1] - prefix[mid + 1]
            up = target * before - low
            down = high - target * after
            cost = up + down
            if cost <= k:
                break
            left += 1
        best = max(best, size)
    return best
