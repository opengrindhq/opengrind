def max_segments(n: int, x: int, y: int, z: int) -> int:
    best = [-1] * (n + 1)
    best[0] = 0
    for length in range(1, n + 1):
        for piece in (x, y, z):
            if piece <= length and best[length - piece] >= 0:
                best[length] = max(best[length], best[length - piece] + 1)
    return best[n]
