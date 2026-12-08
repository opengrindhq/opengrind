def min_prefix_length(r: int, unit: int, arr: list[int]) -> int:
    # Wrong on purpose: compares the total with one rat's food instead of all of them.
    if not arr:
        return -1
    total = 0
    for i, food in enumerate(arr):
        total += food
        if total >= unit:
            return i + 1
    return 0
