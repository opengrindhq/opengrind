"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence by name. Expected outputs are computed by the build, never written here."""


def _ops(rng, capacity, key_range, value_range, count, put_share):
    calls = ["LFUCache"]
    inputs = [[capacity]]
    for _ in range(count):
        if rng.int(1, 100) <= put_share:
            calls.append("put")
            inputs.append([rng.int(0, key_range), rng.int(0, value_range)])
        else:
            calls.append("get")
            inputs.append([rng.int(0, key_range)])
    return {"calls": calls, "inputs": inputs}


def random_small_a(rng):
    return _ops(rng, 3, 5, 99, 40, 60)


def random_small_b(rng):
    return _ops(rng, 6, 12, 999, 80, 50)


def churn(rng):
    # Far more keys than slots, and most calls write: nearly every put has to remove a key.
    return _ops(rng, 5000, 20000, 1000000000, 100000, 70)


def at_limit(rng):
    # The largest allowed run: capacity 10,000 and 200,000 calls over keys up to 10^5.
    return _ops(rng, 10000, 100000, 1000000000, 200000, 50)
