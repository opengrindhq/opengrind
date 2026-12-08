def find_extrema(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: ties count as lower or higher than a neighbour.
    n = len(arr)
    minima = []
    maxima = []
    for i in range(n):
        neighbours = [arr[j] for j in (i - 1, i + 1) if 0 <= j < n]
        if all(arr[i] <= x for x in neighbours):
            minima.append(i)
        if all(arr[i] >= x for x in neighbours):
            maxima.append(i)
    return [minima or [-1], maxima or [-1]]
