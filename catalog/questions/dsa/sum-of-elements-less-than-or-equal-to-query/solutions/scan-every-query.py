def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    out = []
    for q in queries:
        total = 0
        for v in arr:
            if v <= q:
                total += v
        out.append(total)
    return out
