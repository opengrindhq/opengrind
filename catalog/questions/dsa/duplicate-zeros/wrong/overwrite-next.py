def duplicate_zeros(arr: list[int]) -> None:
    # Wrong on purpose: the copy overwrites the value that follows the zero.
    n = len(arr)
    i = 0
    while i < n - 1:
        if arr[i] == 0:
            arr[i + 1] = 0
            i += 2
        else:
            i += 1
