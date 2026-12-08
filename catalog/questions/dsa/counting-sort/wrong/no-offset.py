def counting_sort(arr: list[int]) -> list[int]:
    # Wrong on purpose: use each value directly as an index, with no shift for negatives.
    counts = [0] * 10001
    for x in arr:
        counts[x] += 1
    out = []
    for v in range(10001):
        out.extend([v] * counts[v])
    return out
