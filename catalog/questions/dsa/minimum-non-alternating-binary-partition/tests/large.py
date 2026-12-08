N = 100_000


def random_string(rng):
    s = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": s, "frame": rng.int(1_000, 100_000)}


def short_frame(rng):
    s = "".join("1" if rng.int(0, 1) else "0" for _ in range(N))
    return {"s": s, "frame": rng.int(2, 60)}


def alternating_string(rng):
    # Every piece alternates, so no valid cut exists.
    return {"s": "01" * (N // 2), "frame": N}


def zeros_string(rng):
    # One long run of equal characters: the whole string is a single valid piece.
    return {"s": "0" * N, "frame": N}
