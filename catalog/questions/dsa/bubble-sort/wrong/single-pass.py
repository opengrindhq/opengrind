def bubble_sort(arr: list[int]) -> None:
    # Wrong on purpose: one walk over the array, never repeated.
    for j in range(len(arr) - 1):
        if arr[j] > arr[j + 1]:
            arr[j], arr[j + 1] = arr[j + 1], arr[j]
