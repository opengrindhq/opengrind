def index_parity_gaps(arr: list[int]) -> list[int]:
    totals = [0, 0]
    seen = [False, False]
    for i, value in enumerate(arr):
        p = i % 2
        if not seen[p]:
            totals[p] = value
            seen[p] = True
        else:
            totals[p] = abs(totals[p] - value)
    return totals
