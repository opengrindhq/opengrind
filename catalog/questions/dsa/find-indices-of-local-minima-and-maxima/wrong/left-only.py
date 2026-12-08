def find_extrema(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: each index is compared only with the one on its left.
    minima = []
    maxima = []
    for i in range(1, len(arr)):
        if arr[i] < arr[i - 1]:
            minima.append(i)
        elif arr[i] > arr[i - 1]:
            maxima.append(i)
    return [minima or [-1], maxima or [-1]]
