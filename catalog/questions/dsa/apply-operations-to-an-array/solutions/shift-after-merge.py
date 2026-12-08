def apply_operations(nums: list[int]) -> list[int]:
    values = list(nums)
    n = len(values)
    for i in range(n - 1):
        if values[i] == values[i + 1]:
            values[i] *= 2
            values[i + 1] = 0
    kept = [v for v in values if v != 0]
    return kept + [0] * (n - len(kept))
