"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def code_from_index(i):
    # Three letters from a number: a distinct code for every i below 17,576.
    return LETTERS[i // 676 % 26] + LETTERS[i // 26 % 26] + LETTERS[i % 26]


def random_code(rng):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(3))


def chain(rng):
    # One long route from JFK through 300 airports, with the legs shuffled.
    route = ["JFK"] + [code_from_index(i) for i in range(300)]
    tickets = [[route[i], route[i + 1]] for i in range(300)]
    rng.shuffle(tickets)
    return {"tickets": tickets}


def random_walk(rng):
    # A random route from JFK among 30 airports; its 300 legs become the tickets, shuffled.
    pool = ["JFK"]
    while len(pool) < 30:
        code = random_code(rng)
        if code not in pool:
            pool.append(code)
    path = ["JFK"]
    for _ in range(300):
        nxt = pool[rng.int(0, len(pool) - 1)]
        while nxt == path[-1]:
            nxt = pool[rng.int(0, len(pool) - 1)]
        path.append(nxt)
    tickets = [[path[i], path[i + 1]] for i in range(300)]
    rng.shuffle(tickets)
    return {"tickets": tickets}


def hub(rng):
    # JFK and 150 other airports: every trip goes out from JFK and comes back to it.
    spokes = []
    while len(spokes) < 150:
        code = random_code(rng)
        if code != "JFK" and code not in spokes:
            spokes.append(code)
    tickets = []
    for code in spokes:
        tickets.append(["JFK", code])
        tickets.append([code, "JFK"])
    rng.shuffle(tickets)
    return {"tickets": tickets}
