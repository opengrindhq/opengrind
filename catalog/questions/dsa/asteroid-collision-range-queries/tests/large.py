# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 1000


def random_big(rng):
    # Random nonzero sizes and random directions, with random query ranges.
    asteroids = []
    for _ in range(N):
        size = rng.int(1, 1000)
        asteroids.append(size if rng.int(0, 1) == 0 else -size)
    lefts = []
    rights = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        lefts.append(min(a, b))
        rights.append(max(a, b))
    return {"asteroids": asteroids, "lefts": lefts, "rights": rights}


def full_range(rng):
    # Right-movers fill the first half, left-movers the second half, so every collision happens at the
    # middle boundary. Every query covers the whole row, so each query repeats the full work.
    asteroids = []
    for i in range(N):
        size = rng.int(1, 1000)
        asteroids.append(size if i < N // 2 else -size)
    return {"asteroids": asteroids, "lefts": [0] * N, "rights": [N - 1] * N}


def all_right(rng):
    # Every asteroid moves right at the largest size: nothing ever collides.
    asteroids = [1000] * N
    lefts = []
    rights = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        lefts.append(min(a, b))
        rights.append(max(a, b))
    return {"asteroids": asteroids, "lefts": lefts, "rights": rights}


def wave(rng):
    # Directions alternate right and left, so almost every neighbouring pair collides.
    asteroids = []
    for i in range(N):
        size = rng.int(1, 1000)
        asteroids.append(size if i % 2 == 0 else -size)
    lefts = []
    rights = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        lefts.append(min(a, b))
        rights.append(max(a, b))
    return {"asteroids": asteroids, "lefts": lefts, "rights": rights}
