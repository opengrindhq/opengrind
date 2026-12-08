"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name:
the class name first, then the constructor's arguments, then each call's arguments.
Expected outputs are computed by the build, never written here."""

N = 100_000
STEPS = 10_000  # at most 10^4 calls to each function


def _bank(rng, n, span, max_money):
    balance = [rng.int(0, 10**12) for _ in range(n)]
    calls = ["Bank"]
    inputs = [[balance]]
    for _ in range(STEPS):
        r = rng.int(0, 2)
        if r == 0:
            calls.append("deposit")
            inputs.append([rng.int(1, span), rng.int(0, max_money)])
        elif r == 1:
            calls.append("withdraw")
            inputs.append([rng.int(1, span), rng.int(0, max_money)])
        else:
            calls.append("transfer")
            inputs.append([rng.int(1, span), rng.int(1, span), rng.int(0, max_money)])
    return {"calls": calls, "inputs": inputs}


def mixed_large(rng):
    return _bank(rng, N, N, 10**12)


def out_of_range(rng):
    # Only 40,000 accounts exist, but calls name accounts up to 100,000, so many are refused.
    return _bank(rng, 40_000, N, 10**6)


def small_moves(rng):
    return _bank(rng, N, N, 10**9)
