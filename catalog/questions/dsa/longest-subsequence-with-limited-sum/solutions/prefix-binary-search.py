def answer_queries(nums: list[int], queries: list[int]) -> list[int]:
    ordered = sorted(nums)
    totals = []  # totals[i] adds up the i + 1 smallest numbers
    total = 0
    for x in ordered:
        total += x
        totals.append(total)

    lengths = []
    for limit in queries:
        # lo numbers surely fit, and more than hi surely don't.
        lo, hi = 0, len(totals)
        while lo < hi:
            mid = (lo + hi) // 2
            count = mid + 1
            if totals[mid] <= limit:
                lo = count
            else:
                hi = mid
        lengths.append(lo)
    return lengths
