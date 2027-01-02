def swap_adjacent_pairs(arr: list[int]) -> list[int]:
    stop = len(arr) - 1
    for i in range(0, stop, 2):
        arr[i], arr[i + 1] = arr[i + 1], arr[i]
    return arr
