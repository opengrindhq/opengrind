def apply_range_updates(length: int, updates: list[list[int]]) -> list[int]:
    # Wrong on purpose: each update sets its cells instead of adding to them.
    arr = [0] * length
    for start, end, inc in updates:
        for i in range(start, end + 1):
            arr[i] = inc
    return arr
