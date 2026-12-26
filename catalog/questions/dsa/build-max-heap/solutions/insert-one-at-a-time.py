def build_max_heap(arr: list[int]) -> None:
    for i in range(1, len(arr)):
        # arr[0..i-1] is already a max-heap. The value at i joins it at the bottom.
        j = i
        while j > 0:
            parent = (j - 1) // 2
            if arr[parent] >= arr[j]:
                break
            arr[parent], arr[j] = arr[j], arr[parent]
            j = parent
