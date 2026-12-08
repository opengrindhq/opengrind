def min_prefix_length(r: int, unit: int, arr: list[int]) -> int:
    if not arr:
        return -1
    target = r * unit
    total = 0
    for i, food in enumerate(arr):
        total += food
        if total >= target:
            return i + 1
    return 0
