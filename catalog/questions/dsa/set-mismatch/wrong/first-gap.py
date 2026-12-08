def find_error_nums(nums: list[int]) -> list[int]:
    # Wrong on purpose: takes the first gap in the sorted list as the missing number.
    ordered = sorted(nums)
    dup = None
    missing = None
    for i, v in enumerate(ordered):
        if i > 0 and v == ordered[i - 1]:
            dup = v
        if missing is None and v != i + 1:
            missing = i + 1
    return [dup, missing]
