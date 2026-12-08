"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LIMIT = 100000


def _sequence(n, ops):
    return {"calls": ["SeatManager"] + [name for name, _ in ops], "inputs": [[n]] + [args for _, args in ops]}


def _churn(rng, n, count):
    # Only seats this generator knows are taken are given back, so every call stays valid.
    ops = []
    reserved = []  # seats taken right now, in no order
    pool = []      # seats given back, sorted from the last sort; pool[head:] are still waiting
    head = 0
    fresh = 1      # lowest seat never handed out
    while len(ops) < count:
        for _ in range(rng.int(1, 40)):
            if len(ops) >= count or len(reserved) >= n:
                break
            if head < len(pool):
                seat = pool[head]
                head += 1
            else:
                seat = fresh
                fresh += 1
            reserved.append(seat)
            ops.append(("reserve", []))
        for _ in range(rng.int(0, 30)):
            if len(ops) >= count or not reserved:
                break
            i = rng.int(0, len(reserved) - 1)
            seat = reserved[i]
            reserved[i] = reserved[-1]
            reserved.pop()
            pool.append(seat)
            ops.append(("unreserve", [seat]))
        pool = sorted(pool[head:])
        head = 0
    return ops


def fill_every_seat(rng):
    # Every seat of the largest row is taken once, one after another.
    return _sequence(LIMIT, [("reserve", []) for _ in range(LIMIT)])


def big_churn(rng):
    return _sequence(LIMIT, _churn(rng, LIMIT, LIMIT))


def small_pool_churn(rng):
    return _sequence(12, _churn(rng, 12, LIMIT))
