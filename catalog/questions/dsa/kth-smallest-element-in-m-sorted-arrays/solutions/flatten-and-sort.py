def kth_smallest(arrays: list[list[int]], k: int) -> int:
    gathered = []
    for arr in arrays:
        for v in arr:
            gathered.append(v)
    values = sorted(gathered)
    # k counts from 1, and positions count from 0.
    position = k - 1
    return values[position]
