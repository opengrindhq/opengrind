"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def mixed_ops(rng):
    calls, inputs = ["Router"], [[1000]]
    ts = 1
    for _ in range(60000):
        r = rng.int(0, 9)
        if r < 6:
            ts += rng.int(0, 2)
            calls.append("add_packet")
            inputs.append([rng.int(1, 50), rng.int(1, 50), ts])
        elif r < 8:
            calls.append("forward_packet")
            inputs.append([])
        else:
            start = rng.int(1, ts)
            calls.append("get_count")
            inputs.append([rng.int(1, 50), start, rng.int(start, ts)])
    return {"calls": calls, "inputs": inputs}


def stream_counts(rng):
    # Nearly fifty thousand packets stored at once, then as many range counts as the call limit allows.
    calls, inputs = ["Router"], [[100000]]
    for i in range(49000):
        calls.append("add_packet")
        inputs.append([rng.int(1, 200000), rng.int(1, 200), i + 1])
    for _ in range(50000):
        start = rng.int(1, 49000)
        calls.append("get_count")
        inputs.append([rng.int(1, 200), start, rng.int(start, 49000)])
    return {"calls": calls, "inputs": inputs}


def tied_timestamps(rng):
    # Few distinct timestamps with many packets sharing each one, so duplicates and drops at a tie come up often.
    stamps = sorted(rng.int(1, 30) for _ in range(40000))
    calls, inputs = ["Router"], [[50]]
    for t in stamps:
        calls.append("add_packet")
        inputs.append([rng.int(1, 20), rng.int(1, 20), t])
        r = rng.int(0, 7)
        if r < 2:
            calls.append("forward_packet")
            inputs.append([])
        elif r == 2:
            calls.append("get_count")
            inputs.append([rng.int(1, 20), 1, t])
    return {"calls": calls, "inputs": inputs}
