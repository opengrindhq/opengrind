def swap_adjacent_pairs(arr: list[int]) -> list[int]:
    # Wrong on purpose: the range stops two short of the end, so the last pair is missed when the length is even.
    for i in range(0, len(arr) - 2, 2):
        arr[i], arr[i + 1] = arr[i + 1], arr[i]
    return arr
