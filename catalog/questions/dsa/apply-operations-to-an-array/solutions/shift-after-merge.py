def apply_operations(nums: list[int]) -> list[int]:
    values = list(nums)
    n = len(values)
    for i in range(n - 1):
        first, second = values[i], values[i + 1]
        if first == second:
            values[i] *= 2
            values[i + 1] = 0
    kept = []
    for v in values:
        if v != 0:
            kept.append(v)
    return kept + [0] * (n - len(kept))
