def find_extrema(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: only inner indices are checked, so the two ends never count.
    n = len(arr)
    minima = []
    maxima = []
    for i in range(1, n - 1):
        if arr[i] < arr[i - 1] and arr[i] < arr[i + 1]:
            minima.append(i)
        if arr[i] > arr[i - 1] and arr[i] > arr[i + 1]:
            maxima.append(i)
    return [minima or [-1], maxima or [-1]]
