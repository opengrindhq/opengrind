"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_events(rng):
    # A thousand presses: random buttons, and each press comes 1 to 100 units after the last.
    events = []
    time = 0
    for _ in range(1000):
        time += rng.int(1, 100)
        events.append([rng.int(1, 100000), time])
    return {"events": events}


def steady_gaps(rng):
    # A thousand presses, each 100 units after the one before, so every push takes 100 units.
    return {"events": [[rng.int(1, 100000), (i + 1) * 100] for i in range(1000)]}


def few_buttons(rng):
    # A thousand presses on only three buttons, with random gaps.
    events = []
    time = 0
    for _ in range(1000):
        time += rng.int(1, 100)
        events.append([rng.int(1, 3), time])
    return {"events": events}
