"""Generators for the large and random tests. Each takes the harness's seeded rng and returns the arguments by name.
Every query is valid: a room is booked only when free and freed only when booked."""

N = 100_000
ROOMS = [str(f) + chr(65 + r) for f in range(10) for r in range(26)]


def random_short(rng):
    booked = set()
    queries = []
    for _ in range(40):
        key = ROOMS[rng.int(0, 259)]
        if key in booked:
            booked.remove(key)
            queries.append('-' + key)
        else:
            booked.add(key)
            queries.append('+' + key)
    return {'queries': queries}


def random_toggle(rng):
    booked = set()
    queries = []
    for _ in range(N):
        key = ROOMS[rng.int(0, 259)]
        if key in booked:
            booked.remove(key)
            queries.append('-' + key)
        else:
            booked.add(key)
            queries.append('+' + key)
    return {'queries': queries}


def fill_and_empty(rng):
    # Book every room once, then toggle random rooms for the rest of the list.
    booked = set(ROOMS)
    queries = ['+' + key for key in ROOMS]
    for _ in range(N - len(ROOMS)):
        key = ROOMS[rng.int(0, 259)]
        if key in booked:
            booked.remove(key)
            queries.append('-' + key)
        else:
            booked.add(key)
            queries.append('+' + key)
    return {'queries': queries}


def ping_pong(rng):
    # One room booked and freed over and over: 50,000 bookings, all on the same room.
    queries = []
    for _ in range(N // 2):
        queries.append('+3K')
        queries.append('-3K')
    return {'queries': queries}
