def largest_set_size(first: list[int], second: list[int]) -> int:
    # Wrong on purpose: counts every distinct value across both lists, then caps at the list length.
    union = len(set(first) | set(second))
    return min(union, len(first))
