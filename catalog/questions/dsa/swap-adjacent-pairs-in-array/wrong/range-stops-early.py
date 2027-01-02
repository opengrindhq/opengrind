def swap_adjacent_pairs(arr: list[int]) -> list[int]:
    # Wrong on purpose: stop is one position too early, so the last pair is missed when the length is even.
    stop = len(arr) - 2
    for i in range(0, stop, 2):
        arr[i], arr[i + 1] = arr[i + 1], arr[i]
    return arr
