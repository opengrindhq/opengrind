def smallest_distance_pair(nums: list[int], k: int) -> int:
    # Wrong on purpose: only neighbours in sorted order are compared.
    s = sorted(nums)
    gaps = sorted(s[i + 1] - s[i] for i in range(len(s) - 1))
    return gaps[k - 1]
