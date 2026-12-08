"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

PEOPLE = 12
PAYMENTS = 8


def random_eight(rng):
    # Eight payments between random people, with a random amount each.
    transactions = []
    for _ in range(PAYMENTS):
        giver = rng.int(0, PEOPLE - 1)
        receiver = rng.int(0, PEOPLE - 2)
        if receiver >= giver:
            receiver += 1
        transactions.append([giver, receiver, rng.int(1, 100)])
    return {"transactions": transactions}


def ring_eight(rng):
    # Each person pays the next one in a ring, so the payments go around in a circle.
    return {"transactions": [[i, (i + 1) % PAYMENTS, 1 + i * 12] for i in range(PAYMENTS)]}


def chain_eight(rng):
    # Each payment passes on from the one before, so the debts run down a line from 0 to 8.
    return {"transactions": [[i, i + 1, 100 - i * 11] for i in range(PAYMENTS)]}
