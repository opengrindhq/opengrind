def extreme_medians(nums: list[int], k: int) -> list[int]:
    s = sorted(nums)
    n = len(s)
    m = (k - 1) // 2  # zero-based median slot: (k + 1) / 2 - 1 when k is odd, k / 2 - 1 when even
    return [s[n - k + m], s[m]]
