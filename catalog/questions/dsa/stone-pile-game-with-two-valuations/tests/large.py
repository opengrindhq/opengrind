"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {
        "alice_values": [rng.int(1, 100) for _ in range(N)],
        "bob_values": [rng.int(1, 100) for _ in range(N)],
    }


def odd_hundreds(rng):
    # An odd pile of stones, all worth the limit to both players.
    return {"alice_values": [100] * 99_999, "bob_values": [100] * 99_999}


def mirrored(rng):
    # Every stone's two values add up to 101, so every stone ties on the combined value.
    alice = [rng.int(1, 100) for _ in range(N)]
    return {"alice_values": alice, "bob_values": [101 - a for a in alice]}
