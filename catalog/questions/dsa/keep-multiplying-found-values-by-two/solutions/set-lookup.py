def find_final_value(nums: list[int], original: int) -> int:
    present = set(nums)
    while original in present:
        original *= 2
    return original
