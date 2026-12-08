def count_elements(nums: list[int]) -> int:
    # Wrong on purpose: assumes exactly one lowest and one highest entry, and drops those two.
    return len(sorted(nums)) - 2
