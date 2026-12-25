def apply_operations(nums: list[int]) -> list[int]:
    # Wrong on purpose: takes the zeros out first, then does the steps on the shorter list.
    n = len(nums)
    values = [v for v in nums if v != 0]
    for i in range(len(values) - 1):
        first, second = values[i], values[i + 1]
        if first == second:
            values[i] *= 2
            values[i + 1] = 0
    kept = [v for v in values if v != 0]
    return kept + [0] * (n - len(kept))
