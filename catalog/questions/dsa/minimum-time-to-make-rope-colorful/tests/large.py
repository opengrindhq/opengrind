"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def same_colour(rng):
    # One colour for the whole rope, every balloon at the top of the time range.
    return {"colors": "a" * N, "needed_time": [10_000] * N}


def two_colours(rng):
    return {
        "colors": "".join("ab"[rng.int(0, 1)] for _ in range(N)),
        "needed_time": [rng.int(1, 10_000) for _ in range(N)],
    }


def three_colours(rng):
    return {
        "colors": "".join("abc"[rng.int(0, 2)] for _ in range(N)),
        "needed_time": [rng.int(1, 10_000) for _ in range(N)],
    }
