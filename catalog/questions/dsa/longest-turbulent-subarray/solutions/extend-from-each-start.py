def max_turbulence_size(arr: list[int]) -> int:
    n = len(arr)
    best = 1
    for start in range(n):
        length = 1
        for k in range(start, n - 1):
            a, b = arr[k], arr[k + 1]
            if a == b:
                break
            rising = a < b
            # Two steps in the same direction in a row end the run.
            if k > start and rising == (arr[k - 1] < a):
                break
            length += 1
        best = max(best, length)
    return best
