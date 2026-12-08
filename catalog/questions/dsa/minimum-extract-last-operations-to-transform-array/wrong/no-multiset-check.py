def min_extract_operations(current: list[int], desired: list[int]) -> int:
    # Wrong on purpose: never checks that the two arrays hold the same values.
    if len(current) != len(desired):
        return -1
    kept = 0
    for value in desired:
        if kept < len(current) and value == current[kept]:
            kept += 1
    return len(current) - kept
