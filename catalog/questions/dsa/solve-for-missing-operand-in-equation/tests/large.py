N = 10000


def random_batch(rng):
    equations = []
    for _ in range(N):
        total = rng.int(-10**9, 10**9)
        known = rng.int(-10**9, 10**9)
        if rng.int(0, 1) == 0:
            equations.append(f"x+{known}={total}")
        else:
            equations.append(f"{known}+x={total}")
    return {"equations": equations}


def extreme_batch(rng):
    values = [-10**9, -1, 0, 1, 10**9]
    equations = []
    for _ in range(N):
        total = values[rng.int(0, 4)]
        known = values[rng.int(0, 4)]
        if rng.int(0, 1) == 0:
            equations.append(f"x+{known}={total}")
        else:
            equations.append(f"{known}+x={total}")
    return {"equations": equations}
