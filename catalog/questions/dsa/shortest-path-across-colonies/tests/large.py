# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

COLONIES = 1000
HOUSES = 100


def random_mesh(rng):
    # Twenty thousand random secret paths, scattered over all colonies and houses.
    paths = []
    for _ in range(20000):
        paths.append([rng.int(0, COLONIES - 1), rng.int(0, HOUSES - 1), rng.int(0, COLONIES - 1), rng.int(0, HOUSES - 1)])
    return {'colonies': COLONIES, 'houses': HOUSES, 'paths': paths, 'source_colony': rng.int(0, COLONIES - 1), 'source_house': rng.int(0, HOUSES - 1), 'target_colony': rng.int(0, COLONIES - 1), 'target_house': rng.int(0, HOUSES - 1)}


def far_corners(rng):
    # No secret paths: the only way is along the chain of colonies, from one corner to the opposite one.
    return {'colonies': COLONIES, 'houses': HOUSES, 'paths': [], 'source_colony': 0, 'source_house': 0, 'target_colony': COLONIES - 1, 'target_house': HOUSES - 1}


def secret_lattice(rng):
    # Two secret paths leave every colony, each to a random house in a random colony.
    paths = []
    for c in range(COLONIES):
        for _ in range(2):
            paths.append([c, rng.int(0, HOUSES - 1), rng.int(0, COLONIES - 1), rng.int(0, HOUSES - 1)])
    return {'colonies': COLONIES, 'houses': HOUSES, 'paths': paths, 'source_colony': rng.int(0, COLONIES - 1), 'source_house': rng.int(0, HOUSES - 1), 'target_colony': rng.int(0, COLONIES - 1), 'target_house': rng.int(0, HOUSES - 1)}
