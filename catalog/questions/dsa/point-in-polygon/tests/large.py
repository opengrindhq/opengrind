"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The fence is two chains of 1000 vertices: a lower chain near y = -10000 and an upper chain near y = 10000."""


def band_random(rng):
    lower = [(-10000 + 20 * k, rng.int(-10000, -9000)) for k in range(1000)]
    upper = [(-10000 + 20 * k, rng.int(9000, 10000)) for k in range(999, -1, -1)]
    pts = lower + upper
    return {"xs": [p[0] for p in pts], "ys": [p[1] for p in pts], "px": rng.int(-10000, 10000), "py": rng.int(-10000, 10000)}


def band_vertex(rng):
    # The animal stands on a lower vertex, so the boundary check must fire at the largest size.
    lower = [(-10000 + 20 * k, rng.int(-10000, -9000)) for k in range(1000)]
    upper = [(-10000 + 20 * k, rng.int(9000, 10000)) for k in range(999, -1, -1)]
    pts = lower + upper
    k = rng.int(0, 999)
    return {"xs": [p[0] for p in pts], "ys": [p[1] for p in pts], "px": lower[k][0], "py": lower[k][1]}
