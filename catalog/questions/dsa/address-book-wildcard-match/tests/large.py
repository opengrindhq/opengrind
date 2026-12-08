# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

STREETS = ["Oak Street", "Elm Avenue", "Pine Road", "Maple Drive", "Cedar Court", "Birch Lane"]
CITIES = ["Springfield", "Quincy", "Ames", "Dayton", "Reno", "Erie"]
STATES = ["IL", "MA", "IA", "OH", "NV", "PA"]
N = 100_000


def random_book(rng):
    book = []
    for _ in range(N):
        k = rng.int(0, 5)
        book.append([str(rng.int(1, 9999)), STREETS[k], CITIES[k], STATES[rng.int(0, 5)]])
    return {"addresses": book, "query": ["", STREETS[rng.int(0, 5)], "", STATES[rng.int(0, 5)]]}


def no_match(rng):
    book = []
    for _ in range(N):
        book.append([str(rng.int(1, 9999)), STREETS[rng.int(0, 5)], CITIES[rng.int(0, 5)], STATES[rng.int(0, 5)]])
    # No stored state is WA, so nothing can match.
    return {"addresses": book, "query": ["", "", "", "WA"]}


def last_match(rng):
    book = [[str(i % 9999 + 1), STREETS[i % 6], CITIES[i % 6], STATES[i % 6]] for i in range(N)]
    # Only the final address matches, so the scan must reach the end.
    book[-1] = ["4242", "Harbor Way", "Boston", "MA"]
    return {"addresses": book, "query": ["4242", "Harbor Way", "", ""]}
