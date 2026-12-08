"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CALLS = 100_000


def mixed_calls(rng):
    # 100,000 calls in all. The first is an update; the rest mix updates, some of them corrections of an
    # earlier timestamp, with the three queries.
    calls = ["StockPrice"]
    inputs = [[]]
    stamps = []
    for i in range(CALLS - 1):
        if i == 0 or rng.int(0, 2) < 2:
            if stamps and rng.int(0, 3) == 0:
                timestamp = stamps[rng.int(0, len(stamps) - 1)]
            else:
                timestamp = rng.int(1, 1_000_000_000)
                stamps.append(timestamp)
            calls.append("update")
            inputs.append([timestamp, rng.int(1, 1_000_000_000)])
        else:
            calls.append(["current", "maximum", "minimum"][rng.int(0, 2)])
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def rising_calls(rng):
    # 50,000 updates with rising timestamps, then 49,999 queries spread over the three kinds.
    calls = ["StockPrice"]
    inputs = [[]]
    for timestamp in range(1, 50_001):
        calls.append("update")
        inputs.append([timestamp, rng.int(1, 1_000_000_000)])
    for _ in range(49_999):
        calls.append(["current", "maximum", "minimum"][rng.int(0, 2)])
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
