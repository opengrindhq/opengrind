def two_sum(numbers, target):
    # Wrong on purpose: the partner search covers the whole list, so a value can be its own partner.
    n = len(numbers)
    for i in range(n):
        lo, hi = 0, n - 1
        want = target - numbers[i]
        while lo <= hi:
            mid = (lo + hi) // 2
            if numbers[mid] == want:
                return [min(i, mid) + 1, max(i, mid) + 1]
            if numbers[mid] < want:
                lo = mid + 1
            else:
                hi = mid - 1
    return []
