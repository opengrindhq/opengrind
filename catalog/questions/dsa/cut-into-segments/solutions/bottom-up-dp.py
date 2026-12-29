def max_segments(n: int, x: int, y: int, z: int) -> int:
    best = [-1] * (n + 1)  # -1 marks a length that can't be cut exactly
    best[0] = 0
    for length in range(1, n + 1):
        most = -1
        for piece in (x, y, z):
            if piece <= length:
                left = length - piece
                if best[left] >= 0:
                    most = max(most, best[left] + 1)
        best[length] = most
    return best[n]
