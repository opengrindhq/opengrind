def longest_consecutive(nums: list[int]) -> int:
    # Wrong on purpose: only the run that starts at the smallest value is counted.
    present = set(nums)
    if not present:
        return 0
    value = min(present)
    length = 1
    while value + length in present:
        length += 1
    return length
