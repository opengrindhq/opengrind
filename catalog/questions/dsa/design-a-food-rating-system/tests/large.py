"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 20000
STEPS = 20000
TOP = 100_000_000
CUISINES = ["asian", "greek", "fusion", "bakery", "street"]


def _name(i):
    # Four lowercase letters, all different for every i below 26 ** 4.
    return "".join(chr(97 + (i // 26 ** j) % 26) for j in range(4))


def _session(names, cuisines, ratings, new_rating, rng):
    calls, inputs = ["FoodRatings"], [[names, cuisines, ratings]]
    for step in range(STEPS):
        if rng.int(0, 1):
            calls.append("change_rating")
            inputs.append([names[rng.int(0, N - 1)], new_rating(rng, step)])
        else:
            calls.append("highest_rated")
            inputs.append([CUISINES[rng.int(0, len(CUISINES) - 1)]])
    return {"calls": calls, "inputs": inputs}


def mixed_menu(rng):
    names = [_name(i) for i in range(N)]
    cuisines = [CUISINES[rng.int(0, len(CUISINES) - 1)] for _ in range(N)]
    ratings = [rng.int(1, TOP) for _ in range(N)]
    return _session(names, cuisines, ratings, lambda r, step: r.int(1, TOP), rng)


def heavy_ties(rng):
    names = [_name(i) for i in range(N)]
    cuisines = [CUISINES[rng.int(0, len(CUISINES) - 1)] for _ in range(N)]
    ratings = [rng.int(1, 3) for _ in range(N)]
    return _session(names, cuisines, ratings, lambda r, step: r.int(1, 3), rng)


def climbing(rng):
    names = [_name(i) for i in range(N)]
    cuisines = [CUISINES[i % len(CUISINES)] for i in range(N)]
    ratings = [rng.int(1, 1000) for _ in range(N)]
    # Each change lands above the one before it, so the newest food is often the answer.
    return _session(names, cuisines, ratings, lambda r, step: 1000 + 4900 * step, rng)
