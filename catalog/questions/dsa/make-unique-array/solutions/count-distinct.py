def min_removals(arr: list[int]) -> int:
    return len(arr) - len(set(arr))
