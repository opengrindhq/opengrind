"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 100_000


def _session(n, order, every):
    # The class name first, then each upload, with a longest call after every `every`-th upload, and a last one.
    calls = ["UploadPrefix"]
    inputs = [[n]]
    for count, video in enumerate(order, 1):
        calls.append("upload")
        inputs.append([video])
        if count % every == 0:
            calls.append("longest")
            inputs.append([])
    calls.append("longest")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def shuffled_session(rng):
    order = list(range(1, N + 1))
    rng.shuffle(order)
    return _session(N, order, 2)


def rising_session(rng):
    return _session(N, list(range(1, N + 1)), 2)


def reverse_session(rng):
    return _session(N, list(range(N, 0, -1)), 2)
