"""Generators for the large stream tests. Each returns the class calls and their inputs."""

OPS = 100_000


def _name(i):
    # Bijective base 26: 0 gives a, 25 gives z, 26 gives aa.
    n = i + 1
    s = ""
    while n > 0:
        n, r = divmod(n - 1, 26)
        s = chr(97 + r) + s
    return s


def random_stream(rng):
    calls = ["StockBoard"]
    inputs = [[]]
    for step in range(OPS):
        if step % 100 == 99:
            calls.append("query")
            inputs.append([rng.int(1, 1000)])
        else:
            calls.append("update")
            inputs.append([_name(rng.int(0, 1999)), rng.int(0, 1_000_000_000)])
    return {"calls": calls, "inputs": inputs}


def all_equal_stream(rng):
    # Every price at the limit, so every query sums the largest possible prices.
    calls = ["StockBoard"]
    inputs = [[]]
    for step in range(OPS):
        if step % 100 == 99:
            calls.append("query")
            inputs.append([1000])
        else:
            calls.append("update")
            inputs.append([_name(step % 5000), 1_000_000_000])
    return {"calls": calls, "inputs": inputs}


def few_names_stream(rng):
    # Only 50 names keep being rewritten, so old prices must leave the board again and again.
    calls = ["StockBoard"]
    inputs = [[]]
    for step in range(OPS):
        if step % 100 == 99:
            calls.append("query")
            inputs.append([rng.int(1, 1000)])
        else:
            calls.append("update")
            inputs.append([_name(rng.int(0, 49)), rng.int(0, 1_000_000_000)])
    return {"calls": calls, "inputs": inputs}
