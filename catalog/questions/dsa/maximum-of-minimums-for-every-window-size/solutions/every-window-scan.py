def max_of_mins(arr: list[int]) -> list[int]:
    n = len(arr)
    best = [-10**18] * (n + 1)
    for start in range(n):
        low = arr[start]
        for end in range(start, n):
            low = min(low, arr[end])
            size = end - start + 1
            if low > best[size]:
                best[size] = low
    return best[1:]
