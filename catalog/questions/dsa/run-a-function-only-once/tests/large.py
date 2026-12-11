"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LIMIT = 100_000


def _calls(arg_lists):
    return {"calls": ["OnceWrapper"] + ["call"] * len(arg_lists), "inputs": [[]] + [[a] for a in arg_lists]}


def max_args_at_limit(rng):
    return _calls([[LIMIT] * 100, [rng.int(-LIMIT, LIMIT) for _ in range(30)], [-LIMIT] * 100])


def min_args_at_limit(rng):
    return _calls([[-LIMIT] * 100, [LIMIT] * 100, []])


def many_calls(rng):
    return _calls([[rng.int(-LIMIT, LIMIT) for _ in range(20)] for _ in range(10_000)])


def long_args(rng):
    return _calls([[rng.int(-LIMIT, LIMIT) for _ in range(100)] for _ in range(2_000)])
