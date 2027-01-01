def maximum_removals(s: str, p: str, removable: list[int]) -> int:
    low, high = 0, len(removable)
    while low < high:
        mid = (low + high + 1) // 2  # round up, so moving low to mid always makes progress
        gone = set(removable[:mid])
        j = 0  # letters of p found so far
        for idx, ch in enumerate(s):
            if j < len(p) and idx not in gone and ch == p[j]:
                j += 1
        if j == len(p):
            low = mid  # mid works, so every smaller count does too
        else:
            high = mid - 1  # mid fails, so every larger count does too
    return low
