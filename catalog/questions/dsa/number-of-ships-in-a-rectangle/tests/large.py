"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_plane(rng):
    # Ten ships at random integer points of the whole plane, all distinct.
    ships = []
    while len(ships) < 10:
        p = [rng.int(0, 1000), rng.int(0, 1000)]
        if p not in ships:
            ships.append(p)
    return {"sea": ships, "top_right": [1000, 1000], "bottom_left": [0, 0]}


def corner_cluster(rng):
    # Ten ships packed into a small box in the top-right corner, and five more ships outside that box.
    inside = []
    while len(inside) < 10:
        p = [rng.int(900, 1000), rng.int(900, 1000)]
        if p not in inside:
            inside.append(p)
    outside = [[rng.int(0, 899), rng.int(0, 1000)] for _ in range(5)]
    return {"sea": inside + outside, "top_right": [1000, 1000], "bottom_left": [900, 900]}
