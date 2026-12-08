"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def _queue_people(rng, heights):
    # Build the descriptions from a real queue: each count is how many people ahead are at least as tall.
    people = []
    for i, h in enumerate(heights):
        ahead = sum(1 for x in heights[:i] if x >= h)
        people.append([h, ahead])
    rng.shuffle(people)
    return {"people": people}


def full_line(rng):
    # Everyone is the same height, so the counts alone fix the order.
    return _queue_people(rng, [7] * N)


def random_line(rng):
    return _queue_people(rng, [rng.int(0, 1_000_000) for _ in range(N)])


def clustered_line(rng):
    return _queue_people(rng, [rng.int(0, 4) for _ in range(N)])
