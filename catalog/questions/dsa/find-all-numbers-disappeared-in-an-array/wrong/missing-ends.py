def find_disappeared_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: look for gaps only between neighbouring values after sorting.
    values = sorted(nums)
    missing = []
    for i in range(1, len(values)):
        for v in range(values[i - 1] + 1, values[i]):
            missing.append(v)
    return missing
