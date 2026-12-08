"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _round_trip(strs):
    return {"calls": ["Codec", "encode", "decode"], "inputs": [[], [strs], [{"from": 1}]]}


def random_batch(rng):
    strs = ["".join(chr(rng.int(32, 126)) for _ in range(rng.int(0, 200))) for _ in range(200)]
    return _round_trip(strs)


def long_strings(rng):
    strs = ["".join(chr(rng.int(97, 122)) for _ in range(200)) for _ in range(200)]
    return _round_trip(strs)


def delimiter_storm(rng):
    alphabet = "#,:0123456789"
    strs = ["".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(rng.int(1, 60))) for _ in range(200)]
    return _round_trip(strs)
