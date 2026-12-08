"""Generators for large tests."""

M = 500
N = 500


def large_smooth_peak(rng):
    mat = [[0] * N for _ in range(M)]
    for r in range(M):
        for c in range(N):
            dist = abs(r - 250) + abs(c - 250)
            mat[r][c] = 100_000 - dist * 90 + ((r + c) % 2) * 3
    return {"mat": mat}


def large_corner_peak(rng):
    mat = [[0] * N for _ in range(M)]
    for r in range(M):
        for c in range(N):
            mat[r][c] = 1 + r * 95 + c * 95 + ((r + c) % 2) * 2
    return {"mat": mat}


def large_random_grid(rng):
    mat = [[0] * N for _ in range(M)]
    for r in range(M):
        for c in range(N):
            v = rng.int(1, 99_990)
            if r > 0 and v == mat[r - 1][c]:
                v += 1
            if c > 0 and v == mat[r][c - 1]:
                v += 2
            mat[r][c] = v
    return {"mat": mat}
