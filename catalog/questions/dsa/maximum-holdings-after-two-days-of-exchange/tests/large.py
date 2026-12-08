"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_exchange(rng):
    # Each day links the eleven currencies into a random tree, so the rates never contradict and never cycle.
    # Each pair's direction is random too, so some rates are inverted and the answer is not trivially 1.
    codes = ["BAR", "KOV", "LIM", "TEV", "DUR", "PAX", "RIO", "SOL", "VEN", "NOM", "ZED", "HAX"]
    rng.shuffle(codes)
    pairs1 = []
    rates1 = []
    for i in range(1, 11):
        parent = codes[rng.int(0, i - 1)]
        if rng.int(0, 1):
            pairs1.append([codes[i], parent])
        else:
            pairs1.append([parent, codes[i]])
        rates1.append(rng.int(10, 30) / 10)
    pairs2 = []
    rates2 = []
    for i in range(1, 11):
        parent = codes[rng.int(0, i - 1)]
        if rng.int(0, 1):
            pairs2.append([codes[i], parent])
        else:
            pairs2.append([parent, codes[i]])
        rates2.append(rng.int(10, 30) / 10)
    return {"initial_currency": codes[0], "pairs1": pairs1, "rates1": rates1, "pairs2": pairs2, "rates2": rates2}


def deep_exchange(rng):
    # A single chain of eleven currencies, walked out on day one and back on day two.
    codes = ["BAR", "KOV", "LIM", "TEV", "DUR", "PAX", "RIO", "SOL", "VEN", "NOM", "ZED"]
    rng.shuffle(codes)
    pairs1 = []
    rates1 = []
    for i in range(1, 11):
        pairs1.append([codes[i - 1], codes[i]])
        rates1.append(rng.int(10, 30) / 10)
    pairs2 = []
    rates2 = []
    for i in range(10, 0, -1):
        pairs2.append([codes[i], codes[i - 1]])
        rates2.append(rng.int(10, 30) / 10)
    return {"initial_currency": codes[0], "pairs1": pairs1, "rates1": rates1, "pairs2": pairs2, "rates2": rates2}


def star_exchange(rng):
    # The start currency links straight to ten others on each day, in opposite directions.
    codes = ["BAR", "KOV", "LIM", "TEV", "DUR", "PAX", "RIO", "SOL", "VEN", "NOM", "ZED"]
    rng.shuffle(codes)
    pairs1 = []
    rates1 = []
    for i in range(1, 11):
        pairs1.append([codes[0], codes[i]])
        rates1.append(rng.int(10, 30) / 10)
    pairs2 = []
    rates2 = []
    for i in range(1, 11):
        pairs2.append([codes[i], codes[0]])
        rates2.append(rng.int(10, 30) / 10)
    return {"initial_currency": codes[0], "pairs1": pairs1, "rates1": rates1, "pairs2": pairs2, "rates2": rates2}
