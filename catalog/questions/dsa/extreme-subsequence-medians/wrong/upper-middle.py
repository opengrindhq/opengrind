def extreme_medians(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: uses the upper middle slot for even k.
    s = sorted(nums)
    n = len(s)
    m = k // 2
    return [s[n - k + m], s[m]]
