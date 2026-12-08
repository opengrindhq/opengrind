# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

NAMES = ['fmt' + str(i) for i in range(2000)]


def _chain(rng, names, k):
    # A chain of k formats in random order, linked by k - 1 two-format tools.
    order = rng.sample(names, k)
    return [[order[i], order[i + 1]] for i in range(k - 1)], order


def _random_tools(rng, count, names, lo, hi):
    return [rng.sample(names, rng.int(lo, hi)) for _ in range(count)]


def random_mix(rng):
    chain, order = _chain(rng, NAMES, 60)
    tools = chain + _random_tools(rng, 9939, NAMES, 1, 20)
    rng.shuffle(tools)
    return {'tools': tools, 'source': order[0], 'target': order[-1]}


def long_path(rng):
    # Every format sits in one chain, so the only route is all 1,999 tools in order.
    order = rng.sample(NAMES, 2000)
    tools = [[order[i], order[i + 1]] for i in range(1999)]
    rng.shuffle(tools)
    return {'tools': tools, 'source': order[0], 'target': order[-1]}


def dense_mix(rng):
    names = NAMES[:60]
    chain, order = _chain(rng, names, 60)
    tools = chain + _random_tools(rng, 9941, names, 10, 20)
    rng.shuffle(tools)
    return {'tools': tools, 'source': order[0], 'target': order[-1]}
