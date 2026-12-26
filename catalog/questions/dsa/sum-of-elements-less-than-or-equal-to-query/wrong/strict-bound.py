def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: counts only values strictly less than the query.
    values = sorted(arr)
    prefix = [0]  # prefix[k] is the sum of the first k sorted values
    for v in values:
        prefix.append(prefix[-1] + v)

    out = []
    for q in queries:
        # The first lo values are less than q. Every value from index hi on is not.
        lo, hi = 0, len(values)
        while lo < hi:
            mid = (lo + hi) // 2
            if values[mid] < q:
                lo = mid + 1
            else:
                hi = mid
        out.append(prefix[lo])
    return out
