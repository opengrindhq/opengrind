# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Every account is distinct, so the chain never revisits an account.

N = 100_000


def long_chain(rng):
    # Accounts are spread across the range, then the transfers are shuffled.
    ids = list(range(N + 1))
    rng.shuffle(ids)
    accounts = [x * 9000 + rng.int(0, 8999) for x in ids]
    pairs = [[accounts[i], accounts[i + 1]] for i in range(N)]
    rng.shuffle(pairs)
    return {"transfers": pairs}


def long_sorted(rng):
    # The chain runs from account 0 upward, listed in order.
    accounts = [i * 9000 for i in range(N + 1)]
    return {"transfers": [[accounts[i], accounts[i + 1]] for i in range(N)]}


def long_high(rng):
    # Accounts sit near the top of the range, and the transfers are shuffled.
    accounts = [10 ** 9 - i * 9000 for i in range(N + 1)]
    pairs = [[accounts[i], accounts[i + 1]] for i in range(N)]
    rng.shuffle(pairs)
    return {"transfers": pairs}
