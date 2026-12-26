def min_cost(arr: list[int], k: int) -> int:
    # Wrong on purpose: always take the cheapest next jump in reach.
    n = len(arr)
    i, total = 0, 0
    while i < n - 1:
        best = min(range(i + 1, min(n - 1, i + k) + 1), key=lambda j: abs(arr[j] - arr[i]))
        jump = abs(arr[best] - arr[i])
        total += jump
        i = best
    return total
