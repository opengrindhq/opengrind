def max_jumps(arr: list[int], d: int) -> int:
    n = len(arr)
    order = sorted(range(n), key=lambda i: arr[i])
    best = [0] * n
    for i in order:
        first, last = max(0, i - d), min(n - 1, i + d)
        landings = []
        for j in range(i + 1, last + 1):
            if arr[j] >= arr[i]:
                break
            landings.append(j)
        for j in range(i - 1, first - 1, -1):
            if arr[j] >= arr[i]:
                break
            landings.append(j)
        longest, target = 0, -1
        for spot in landings:
            if best[spot] > longest:
                longest, target = best[spot], spot
        best[i] = 1 + longest
    return max(best)
