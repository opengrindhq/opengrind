def find_extrema(arr: list[int]) -> list[list[int]]:
    # Wrong on purpose: a tie passes both tests, so it counts as lower and as higher.
    n = len(arr)
    minima = []
    maxima = []
    for i in range(n):
        neighbours = [arr[j] for j in (i - 1, i + 1) if 0 <= j < n]
        lower = all(arr[i] <= x for x in neighbours)
        higher = all(arr[i] >= x for x in neighbours)
        if lower:
            minima.append(i)
        if higher:
            maxima.append(i)
    return [minima or [-1], maxima or [-1]]
