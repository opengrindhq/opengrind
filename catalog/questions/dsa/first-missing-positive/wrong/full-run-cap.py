def first_missing_positive(nums: list[int]) -> int:
    # Wrong on purpose: only searches up to n - 1, so a full run of values is never answered n + 1.
    present = set(nums)
    n = len(nums)
    for k in range(1, n):
        if k not in present:
            return k
    return n
