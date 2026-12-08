"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name.
Expected outputs are computed by the build, never written here."""


def busy_stream(rng):
    # Messages from a pool of 300, spread over the whole timestamp range.
    calls = ["Logger"]
    inputs = [[]]
    t = 0
    for _ in range(10000):
        t += rng.int(0, 90000)
        calls.append("should_print_message")
        inputs.append([t, "msg-" + str(rng.int(0, 299))])
    return {"calls": calls, "inputs": inputs}


def tight_burst(rng):
    # Five messages hammered by calls that land within a few seconds of each other.
    calls = ["Logger"]
    inputs = [[]]
    t = 999980000
    for _ in range(10000):
        t += rng.int(0, 1)
        calls.append("should_print_message")
        inputs.append([t, "k" + str(rng.int(0, 4))])
    return {"calls": calls, "inputs": inputs}
