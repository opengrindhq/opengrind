"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Every rent is for a free copy and every drop is for a rented one, as the statement requires."""

SHOPS = 300_000
COPIES = 100_000
OPS = 60_000


def _session(rng, shops, movie_max, max_price, ops, search_below, toggle_below):
    entries, seen = [], set()
    while len(entries) < COPIES:
        shop, movie = rng.int(0, shops - 1), rng.int(1, movie_max)
        if (shop, movie) in seen:
            continue
        seen.add((shop, movie))
        entries.append([shop, movie, rng.int(1, max_price)])
    calls, inputs, rented = ["MovieRentingSystem"], [[shops, entries]], [False] * len(entries)
    for _ in range(ops):
        roll = rng.int(1, 100)
        if roll <= search_below:
            calls.append("search")
            inputs.append([entries[rng.int(0, len(entries) - 1)][1]])
        elif roll <= toggle_below:
            i = rng.int(0, len(entries) - 1)
            shop, movie, _price = entries[i]
            calls.append("drop" if rented[i] else "rent")
            rented[i] = not rented[i]
            inputs.append([shop, movie])
        else:
            calls.append("report")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def random_session(rng):
    return _session(rng, SHOPS, 10_000, 10_000, OPS, search_below=30, toggle_below=80)


def rent_heavy(rng):
    return _session(rng, 1_000, 10_000, 10_000, OPS, search_below=10, toggle_below=85)


def search_heavy(rng):
    return _session(rng, 20_000, 10, 3, OPS, search_below=70, toggle_below=90)
