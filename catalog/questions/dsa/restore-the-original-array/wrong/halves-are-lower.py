def recover_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: assume the smaller half of the sorted numbers is the lower list.
    values = sorted(nums)
    half = len(values) // 2
    gap = values[half] - values[0]
    if gap <= 0 or gap % 2:
        return []
    k = gap // 2
    return [v + k for v in values[:half]]
