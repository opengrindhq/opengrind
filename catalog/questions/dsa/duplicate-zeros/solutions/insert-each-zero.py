def duplicate_zeros(arr: list[int]) -> None:
    n = len(arr)
    i = 0
    while i < len(arr):
        if arr[i] == 0:
            arr.insert(i + 1, 0)
            i += 2
        else:
            i += 1
    del arr[n:]
