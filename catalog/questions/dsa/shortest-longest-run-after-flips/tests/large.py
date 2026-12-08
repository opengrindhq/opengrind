"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_bits(rng):
    # 100,000 random bits and a flip budget that leaves the answer somewhere in the middle.
    s = "".join("01"[rng.int(0, 1)] for _ in range(100000))
    return {"s": s, "num_ops": rng.int(0, 2000)}


def alternating_runs(rng):
    # Runs of length 1 to 30 that alternate between 0 and 1, filling the whole string.
    parts = []
    total = 0
    ch = "0"
    while total < 100000:
        r = min(rng.int(1, 30), 100000 - total)
        parts.append(ch * r)
        total += r
        ch = "1" if ch == "0" else "0"
    return {"s": "".join(parts), "num_ops": rng.int(0, 5000)}


def all_zeros(rng):
    # The longest string of one value, with half as many flips as characters.
    return {"s": "0" * 100000, "num_ops": 50000}
