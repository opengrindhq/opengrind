"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_brackets(rng):
    # Random brackets and random locks. The counts rarely settle it, so the order matters.
    s = "".join("(" if rng.int(0, 1) else ")" for _ in range(N))
    locked = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": s, "locked": locked}


def open_then_close(rng):
    # A valid string with nearly every bracket locked. Only a few free brackets are left to set.
    s = "(" * (N // 2) + ")" * (N // 2)
    locked = "".join("0" if rng.int(0, 99) < 3 else "1" for _ in range(N))
    return {"s": s, "locked": locked}


def lock_all_open(rng):
    # Every bracket is locked and open, so no change can close any of them.
    return {"s": "(" * N, "locked": "1" * N}
