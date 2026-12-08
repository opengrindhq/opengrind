"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

SIDE = 100
COUNT = 3000


def random_spread(rng):
    spots = [[x, y] for x in range(SIDE + 1) for y in range(SIDE + 1)]
    return {"trees": rng.sample(spots, COUNT)}


def ring_inner(rng):
    edge = [[x, y] for x in range(SIDE + 1) for y in range(SIDE + 1) if x in (0, SIDE) or y in (0, SIDE)]
    inside = [[x, y] for x in range(1, SIDE) for y in range(1, SIDE)]
    return {"trees": edge + rng.sample(inside, COUNT - len(edge))}
