def rearrange_by_index(arr: list[int]) -> None:
    # Keep every old value safe before anything is overwritten.
    old = arr[:]
    for i in range(len(arr)):
        named = old[i]
        arr[i] = old[named]
