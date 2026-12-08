def count_buses(stops: list[int]) -> list[int]:
    n = len(stops)
    counts = list(stops)
    for i in range(1, n + 1):
        here = counts[i - 1]
        for m in range(2 * i, n + 1, i):
            counts[m - 1] -= here
    return counts
