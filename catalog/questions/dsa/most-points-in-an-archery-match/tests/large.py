"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_holdings(rng):
    alice = [0] * 12
    for _ in range(N):
        alice[rng.int(0, 11)] += 1
    # Alice's arrows add up to numArrows, so the count is the sum itself.
    return {"num_arrows": sum(alice), "alice_arrows": alice}


def one_big(rng):
    alice = [rng.int(0, 2) for _ in range(12)]
    alice[11] = N - sum(alice[:11])
    return {"num_arrows": N, "alice_arrows": alice}


def many_small(rng):
    alice = [rng.int(7_000, 9_000) for _ in range(11)]
    alice.append(N - sum(alice))
    return {"num_arrows": N, "alice_arrows": alice}
