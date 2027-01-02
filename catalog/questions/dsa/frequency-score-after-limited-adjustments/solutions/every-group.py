def max_frequency_score(nums: list[int], k: int) -> int:
    a = sorted(nums)
    n = len(a)
    best = 0
    for left in range(n):
        size = 0
        for right in range(left, n):
            # The cheapest level for a[left..right] is its middle value.
            target = a[(left + right) // 2]
            cost = sum(abs(x - target) for x in a[left:right + 1])
            if cost > k:
                break  # a wider group never costs less
            size = right - left + 1
        best = max(best, size)
    return best
