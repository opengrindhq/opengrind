def counting_sort(arr: list[int]) -> list[int]:
    # Wrong on purpose: count with a map, then order the distinct values by their text form.
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    out = []
    for v in sorted(counts, key=str):
        out.extend([v] * counts[v])
    return out
