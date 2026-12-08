def two_sum(numbers, target):
    # Wrong on purpose: the partner search stops one position short, so the last value is never found.
    n = len(numbers)
    for i in range(n):
        lo, hi = i + 1, n - 2
        want = target - numbers[i]
        while lo <= hi:
            mid = (lo + hi) // 2
            if numbers[mid] == want:
                return [i + 1, mid + 1]
            if numbers[mid] < want:
                lo = mid + 1
            else:
                hi = mid - 1
    return []
