"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PEOPLE = 1000


def random_requests(rng):
    # Random pairs of different people, 1000 forbidden pairs and 1000 requests.
    restrictions = []
    for _ in range(1000):
        x = rng.int(0, PEOPLE - 1)
        y = rng.int(0, PEOPLE - 2)
        restrictions.append([x, y + 1 if y >= x else y])
    requests = []
    for _ in range(1000):
        u = rng.int(0, PEOPLE - 1)
        v = rng.int(0, PEOPLE - 2)
        requests.append([u, v + 1 if v >= u else v])
    return {"n": PEOPLE, "restrictions": restrictions, "requests": requests}


def chain_requests(rng):
    # Forbidden pairs join people from opposite ends, and requests walk along the line one step at a time.
    restrictions = [[i, PEOPLE - 1 - i] for i in range(500)]
    requests = [[i, i + 1] for i in range(PEOPLE - 1)] + [[0, PEOPLE - 1]]
    rng.shuffle(requests)
    return {"n": PEOPLE, "restrictions": restrictions, "requests": requests}


def star_restrictions(rng):
    # Person 0 is forbidden to meet 999 people, plus one more forbidden pair at the far end.
    restrictions = [[0, i] for i in range(1, PEOPLE)] + [[PEOPLE - 2, PEOPLE - 1]]
    requests = []
    for _ in range(1000):
        u = rng.int(0, PEOPLE - 1)
        v = rng.int(0, PEOPLE - 2)
        requests.append([u, v + 1 if v >= u else v])
    return {"n": PEOPLE, "restrictions": restrictions, "requests": requests}
