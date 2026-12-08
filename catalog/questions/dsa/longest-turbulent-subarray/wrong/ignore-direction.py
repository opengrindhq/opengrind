def max_turbulence_size(arr: list[int]) -> int:
    # Wrong on purpose: counts the longest stretch where neighbours differ, ignoring rises and falls.
    best = run = 1
    for i in range(1, len(arr)):
        run = run + 1 if arr[i - 1] != arr[i] else 1
        best = max(best, run)
    return best
