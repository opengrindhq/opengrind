def insertion_sort(arr: list[int]) -> None:
    # Wrong on purpose: the shifting loop stops at index 1, so nothing ever moves into index 0.
    for i in range(1, len(arr)):
        key = arr[i]
        j = i - 1
        while j > 0 and arr[j] > key:
            arr[j + 1] = arr[j]
            j -= 1
        arr[j + 1] = key
