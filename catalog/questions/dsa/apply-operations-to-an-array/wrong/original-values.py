def apply_operations(nums: list[int]) -> list[int]:
    # Wrong on purpose: every pair is compared with the input, not with what earlier steps left.
    original = list(nums)
    values = list(nums)
    n = len(values)
    for i in range(n - 1):
        first, second = original[i], original[i + 1]
        if first == second:
            values[i] *= 2
            values[i + 1] = 0
    kept = [v for v in values if v != 0]
    return kept + [0] * (n - len(kept))
