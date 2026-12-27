def max_jumps(arr: list[int], d: int) -> int:
    n = len(arr)
    order = sorted(range(n), key=lambda i: arr[i])
    best = [0] * n
    for i in order:
        longest, target = 0, -1
        for spot in range(max(0, i - d), min(n, i + d + 1)):
            if arr[spot] < arr[i] and best[spot] > longest:
                longest, target = best[spot], spot
        best[i] = 1 + longest
    return max(best)
