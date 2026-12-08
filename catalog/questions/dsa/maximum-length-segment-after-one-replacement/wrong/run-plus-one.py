def max_consistent_segment(arr: list[int]) -> int:
    # Wrong on purpose: takes the longest run and adds one for a neighbour.
    best = 0
    run = 0
    for i, x in enumerate(arr):
        run = run + 1 if i > 0 and arr[i - 1] == x else 1
        best = max(best, run)
    return min(len(arr), best + 1)
