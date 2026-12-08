def selection_sort(arr: list[int]) -> None:
    # Wrong on purpose: the scan never looks at the last position.
    n = len(arr)
    for i in range(n - 1):
        smallest = i
        for j in range(i + 1, n - 1):
            if arr[j] < arr[smallest]:
                smallest = j
        arr[i], arr[smallest] = arr[smallest], arr[i]
