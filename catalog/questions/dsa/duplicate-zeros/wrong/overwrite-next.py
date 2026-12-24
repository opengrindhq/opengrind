def duplicate_zeros(arr: list[int]) -> None:
    # Wrong on purpose: the copy overwrites the value that follows the zero.
    n = len(arr)
    i = 0
    while i < n - 1:
        value = arr[i]
        if value == 0:
            copy = i + 1
            arr[copy] = 0
            i += 2
        else:
            i += 1
