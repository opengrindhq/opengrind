"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50
TURN = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"}
FIRST = ["1", "6", "8", "9"]
ANY = ["0", "1", "6", "8", "9"]


def _symmetric(rng):
    # Left half is free; the right half is forced so that each pair turns into the other.
    left = [rng.sample(FIRST, 1)[0]] + [rng.sample(ANY, 1)[0] for _ in range(N // 2 - 1)]
    right = [TURN[d] for d in reversed(left)]
    return left + right


def long_true(rng):
    return {"num": "".join(_symmetric(rng))}


def long_random(rng):
    first = str(rng.int(1, 9))
    rest = "".join(str(rng.int(0, 9)) for _ in range(N - 1))
    return {"num": first + rest}


def long_almost(rng):
    digits = _symmetric(rng)
    # Change the last digit to a different valid digit, so only the far pair breaks.
    last = digits[-1]
    digits[-1] = "8" if last != "8" else "0"
    return {"num": "".join(digits)}
