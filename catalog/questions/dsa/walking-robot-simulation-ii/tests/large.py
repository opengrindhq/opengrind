"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _walk(rng, calls, num_lo, num_hi):
    w, h = rng.int(2, 100), rng.int(2, 100)
    names, args = ["Robot"], [[w, h]]
    for _ in range(calls):
        kind = rng.int(0, 2)
        if kind == 0:
            names.append("step")
            args.append([rng.int(num_lo, num_hi)])
        elif kind == 1:
            names.append("get_pos")
            args.append([])
        else:
            names.append("get_dir")
            args.append([])
    return {"calls": names, "inputs": args}


def mixed_walk(rng):
    return _walk(rng, 10_000, 1, 100_000)


def long_steps(rng):
    names, args = ["Robot"], [[100, 100]]
    for _ in range(9_999):
        names.append("step")
        args.append([rng.int(99_000, 100_000)])
    names.append("get_pos")
    args.append([])
    return {"calls": names, "inputs": args}
