def fixed_point(arr: list[int]) -> int:
    for i, value in enumerate(arr):
        if value == i:
            return i
    return -1
