def insertion_sort(arr: list[int]) -> None:
    # Wrong on purpose: one pass that swaps each value with its left neighbour when it is smaller.
    for i in range(1, len(arr)):
        if arr[i] < arr[i - 1]:
            arr[i], arr[i - 1] = arr[i - 1], arr[i]
