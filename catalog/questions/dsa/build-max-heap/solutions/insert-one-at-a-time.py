def build_max_heap(arr: list[int]) -> None:
    for i in range(1, len(arr)):
        j = i
        while j > 0 and arr[(j - 1) // 2] < arr[j]:
            arr[(j - 1) // 2], arr[j] = arr[j], arr[(j - 1) // 2]
            j = (j - 1) // 2
