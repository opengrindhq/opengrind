def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: assumes arr is sorted, so stops at the first value greater than the query.
    out = []
    for q in queries:
        total = 0
        for v in arr:
            if v > q:
                break
            total += v
        out.append(total)
    return out
