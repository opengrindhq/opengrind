"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def full_window(rng):
    # One calculation after the window fills: the largest window the limits allow with 10^5 calls in total.
    m = N - 1
    k = (m - 1) // 2
    calls = ["MKAverage"] + ["add_element"] * (m) + ["calculate_m_k_average"]
    inputs = [[m, k]] + [[rng.int(1, 100_000)] for _ in range(m)] + [[]]
    return {"calls": calls, "inputs": inputs}


def interleaved(rng):
    # Adds and queries alternate, so every query re-trims a full window of 30,000 numbers.
    m, k = 30_000, 5_000
    calls = ["MKAverage"]
    inputs = [[m, k]]
    for _ in range(49_000):
        calls += ["add_element", "calculate_m_k_average"]
        inputs += [[rng.int(1, 100_000)], []]
    return {"calls": calls, "inputs": inputs}
