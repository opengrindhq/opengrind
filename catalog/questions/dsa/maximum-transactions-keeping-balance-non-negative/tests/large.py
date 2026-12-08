N = 100_000


def random_row(rng):
    return {"amounts": [rng.int(-10000, 10000) for _ in range(N)]}


def drain_row(rng):
    # Deposits first, then a long run of heavier debits, so many debits must be given back.
    deposits = [rng.int(1, 5000) for _ in range(N // 2)]
    debits = [rng.int(-10000, -1) for _ in range(N // 2)]
    return {"amounts": deposits + debits}


def alternating_row(rng):
    # Amounts at the limits, alternating in sign.
    return {"amounts": [10000 if i % 2 == 0 else -10000 for i in range(N)]}
