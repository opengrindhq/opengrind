"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

GETS = 100


def _stream(ops):
    return {"calls": ["SummaryRanges"] + [name for name, _ in ops], "inputs": [[]] + [args for _, args in ops]}


def _spread(values, gets):
    # One get_intervals call after every `every` adds, so the gets are spread through the stream.
    every = len(values) // gets
    ops = []
    for i, v in enumerate(values):
        ops.append(("add_num", [v]))
        if (i + 1) % every == 0:
            ops.append(("get_intervals", []))
    return ops


def max_stream(rng):
    # 29,900 adds of values from a small range: most arrivals repeat an earlier number.
    values = [rng.int(0, 300) for _ in range(29900)]
    return _stream(_spread(values, GETS))


def scattered_stream(rng):
    # 20,000 adds of values spread over the whole range.
    values = [rng.int(0, 10000) for _ in range(20000)]
    return _stream(_spread(values, GETS))


def merge_heavy(rng):
    # Every value from 0 to 10,000 except six, in random order: the ranges keep merging, and only a few remain.
    missing = set(rng.sample(range(1, 10000), 6))
    values = [v for v in range(0, 10001) if v not in missing]
    rng.shuffle(values)
    return _stream(_spread(values, GETS))
