def max_dist_to_closest(seats: list[int]) -> int:
    n = len(seats)
    best = 0
    for i in range(n):
        if seats[i] == 1:
            continue
        best = max(best, min(abs(i - j) for j in range(n) if seats[j] == 1))
    return best
