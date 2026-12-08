def unique_occurrences(arr: list[int]) -> bool:
    # Wrong on purpose: asks whether the values are all different, not whether the counts are.
    return len(set(arr)) == len(arr)
