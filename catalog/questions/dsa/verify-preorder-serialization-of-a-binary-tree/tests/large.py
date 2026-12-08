"""Generators for the large tests, at the constraint limit of 10^4 characters. Each takes the harness's seeded `rng`
and returns the arguments by name. The expected answers are computed by the build, never written here."""

LIMIT = 10_000
CHAIN = 2_000


def _grow(rng, limit):
    # Builds a valid listing of at most `limit` characters. Each waiting place must still be filled, so a real value
    # is only added when the rest of the listing can still be closed inside the limit.
    tokens = []
    used = 0
    waiting = 1
    while waiting > 0:
        value = str(rng.int(0, 100))
        cost = len(value) + 1
        # Real values come about three times in five, so the tree grows until the limit closes it off.
        if (not tokens or rng.int(0, 4) < 3) and used + cost + 2 * (waiting + 1) <= limit:
            tokens.append(value)
            used += cost
            waiting += 1
        else:
            tokens.append("#")
            used += 2
            waiting -= 1
    return tokens


def _chain(rng, nulls):
    # A left-leaning chain: every value is the left child of the one before, so the tree is as deep as it is long.
    values = [str(rng.int(0, 100)) for _ in range(CHAIN)]
    return ",".join(values + ["#"] * nulls)


def random_valid(rng):
    return {"preorder": ",".join(_grow(rng, LIMIT))}


def chain_valid(rng):
    return {"preorder": _chain(rng, CHAIN + 1)}


def chain_short(rng):
    # Two # short of a full tree, so two places are still open at the end.
    return {"preorder": _chain(rng, CHAIN - 1)}
