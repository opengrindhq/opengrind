def count_elements(nums: list[int]) -> int:
    # Wrong on purpose: assumes exactly one lowest and one highest entry, and drops those two.
    ordered = sorted(nums)
    count = len(ordered)
    for end in ("first", "last"):
        count -= 1
    return count
