def build_max_heap(arr: list[int]) -> None:
    # Wrong on purpose: the loop stops before index 0, so a root that is too small stays there.
    n = len(arr)
    for start in range(n // 2 - 1, 0, -1):
        i = start
        while True:
            largest = i
            left, right = 2 * i + 1, 2 * i + 2
            if left < n and arr[left] > arr[largest]:
                largest = left
            if right < n and arr[right] > arr[largest]:
                largest = right
            if largest == i:
                break
            arr[i], arr[largest] = arr[largest], arr[i]
            i = largest
