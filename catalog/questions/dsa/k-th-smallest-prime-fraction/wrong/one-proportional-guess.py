def kth_smallest_prime_fraction(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: it takes the fractions to be evenly spread, so one guess should land on place k.
    n = len(arr)
    total = n * (n - 1) // 2
    guess = k / total
    count = 0
    best = None
    j = 1
    for i in range(n - 1):
        top = arr[i]
        nearest = i + 1  # the first value that can go under it
        j = max(j, nearest)
        first = j  # the first bottom looked at for this top
        while j < n and top > guess * arr[j]:
            j += 1
        found = n - j  # this bottom and every later one are small enough
        count += found
        if j < n and (best is None or top * best[1] > best[0] * arr[j]):
            best = (top, arr[j])
    if best is None:
        best = (arr[0], arr[-1])
    return list(best)
