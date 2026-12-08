def min_days(bloom_day: list[int], m: int, k: int) -> int:
    # Wrong on purpose: takes the m times k earliest blooms, ignoring that bouquets need neighbours.
    if m * k > len(bloom_day):
        return -1
    return sorted(bloom_day)[m * k - 1]
