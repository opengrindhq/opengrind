def build_max_heap(arr: list[int]) -> None:
    # Wrong on purpose: swaps once with the larger child and never sinks the moved value any further.
    n = len(arr)
    for start in range(n // 2 - 1, -1, -1):
        largest = start
        left, right = 2 * start + 1, 2 * start + 2
        if left < n and arr[left] > arr[largest]:
            largest = left
        if right < n and arr[right] > arr[largest]:
            largest = right
        if largest != start:
            arr[start], arr[largest] = arr[largest], arr[start]
