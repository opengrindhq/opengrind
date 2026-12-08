def min_operations_to_make_median_k(nums: list[int], k: int) -> int:
    s = sorted(nums)
    n = len(s)
    m = n // 2
    # The median is s[m]. Only the side of it that is on the wrong side of k has to move.
    if s[m] > k:
        return sum(max(0, x - k) for x in s[: m + 1])
    if s[m] < k:
        return sum(max(0, k - x) for x in s[m:])
    return 0
