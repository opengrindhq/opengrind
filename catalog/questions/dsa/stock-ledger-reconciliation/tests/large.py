# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def _names():
    return ['s' + str(i) for i in range(1000)]


def big_random(rng):
    names = _names()
    start = [name + ':' + str(rng.int(0, 10000)) for name in names]
    transactions = [names[rng.int(0, 999)] + ':' + str(rng.int(-10000, 10000)) for _ in range(100000)]
    ending = [name + ':' + str(rng.int(-1000000, 1000000)) for name in names]
    return {'start': start, 'transactions': transactions, 'ending': ending}


def big_matching(rng):
    # Every stock ends exactly where its records say, so the report is empty.
    names = _names()
    counts = {}
    start = []
    for name in names:
        value = rng.int(0, 10000)
        counts[name] = value
        start.append(name + ':' + str(value))
    transactions = []
    for _ in range(100000):
        name = names[rng.int(0, 999)]
        change = rng.int(-10000, 10000)
        counts[name] += change
        transactions.append(name + ':' + str(change))
    ending = [name + ':' + str(counts[name]) for name in names]
    return {'start': start, 'transactions': transactions, 'ending': ending}
