def bubble_sort(arr: list[int]) -> None:
    n = len(arr)
    for end in range(n - 1, 0, -1):
        swapped = False
        for j in range(end):
            if arr[j] > arr[j + 1]:
                arr[j], arr[j + 1] = arr[j + 1], arr[j]
                swapped = True
        if not swapped:
            break
