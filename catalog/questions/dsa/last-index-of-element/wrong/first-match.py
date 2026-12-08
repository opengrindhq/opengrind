def last_index(arr: list[int], x: int) -> int:
    # Wrong on purpose: returns the first occurrence, not the last.
    for i in range(len(arr)):
        if arr[i] == x:
            return i
    return -1
