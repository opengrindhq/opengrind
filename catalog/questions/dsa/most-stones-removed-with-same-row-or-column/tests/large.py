"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_stones(rng):
    # 1000 distinct random points in the 0 to 10,000 square.
    seen = set()
    stones = []
    while len(stones) < 1000:
        point = (rng.int(0, 10_000), rng.int(0, 10_000))
        if point not in seen:
            seen.add(point)
            stones.append([point[0], point[1]])
    return {"stones": stones}


def block_stones(rng):
    # A solid 40 by 25 block of stones: every stone is linked to the rest.
    return {"stones": [[i % 40, i // 40] for i in range(1000)]}


def scattered_stones(rng):
    # No two stones share a row or a column, so nothing can be removed.
    return {"stones": [[i * 10, (i * 37) % 10_001] for i in range(1000)]}
