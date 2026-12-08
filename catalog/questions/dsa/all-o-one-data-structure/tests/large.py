"""Generators for the large and medium tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the call sequence. Expected outputs are computed by the build, never written here."""


def _ops(rng, steps, pool_size, max_len):
    # Random calls that are always valid: a dec only ever names a key that is stored.
    pool = ["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, max_len))) for _ in range(pool_size)]
    calls = ["AllOne"]
    inputs = [[]]
    stored = []  # each stored key appears once per count, so a dec can pick any stored count unit
    for _ in range(steps):
        r = rng.int(0, 9)
        if r < 5 or not stored:
            key = pool[rng.int(0, len(pool) - 1)]
            calls.append("inc")
            inputs.append([key])
            stored.append(key)
        elif r < 8:
            idx = rng.int(0, len(stored) - 1)
            key = stored[idx]
            stored[idx] = stored[-1]
            stored.pop()
            calls.append("dec")
            inputs.append([key])
        else:
            calls.append("get_max_key" if rng.int(0, 1) == 0 else "get_min_key")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def short_ops(rng):
    return _ops(rng, 40, 5, 3)


def random_ops(rng):
    return _ops(rng, 50000, 8000, 10)


def few_keys(rng):
    return _ops(rng, 50000, 6, 3)


def many_keys(rng):
    # 20,000 different four-letter keys, each counted once, then 30,000 queries.
    codes = rng.sample(range(26 ** 4), 20000)
    keys = ["".join(chr(97 + (v // 26 ** p) % 26) for p in range(4)) for v in codes]
    calls = ["AllOne"] + ["inc"] * 20000 + ["get_max_key" if rng.int(0, 1) == 0 else "get_min_key" for _ in range(30000)]
    inputs = [[]] + [[k] for k in keys] + [[] for _ in range(30000)]
    return {"calls": calls, "inputs": inputs}
