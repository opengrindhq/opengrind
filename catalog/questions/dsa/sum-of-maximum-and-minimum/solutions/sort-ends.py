def sum_max_min(arr: list[int]) -> int:
    s = sorted(arr)
    return s[0] + s[-1]
