"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _edges_between_layers(rng, layers):
    # Every team in an earlier layer is stronger than every team in a later layer, so the results are consistent.
    edges = []
    for a in range(len(layers)):
        for b in range(a + 1, len(layers)):
            for winner in layers[a]:
                for loser in layers[b]:
                    edges.append([winner, loser])
    rng.shuffle(edges)
    return edges


def _layers(rng, first, largest_later):
    teams = list(range(N))
    rng.shuffle(teams)
    layers = [teams[:first]]
    rest = teams[first:]
    while rest:
        size = rng.int(1, min(largest_later, len(rest)))
        layers.append(rest[:size])
        rest = rest[size:]
    return layers


def layered_chain(rng):
    # One team per layer: a full straight line, with the maximum number of edges.
    teams = list(range(N))
    rng.shuffle(teams)
    return {"n": N, "edges": _edges_between_layers(rng, [[team] for team in teams])}


def layered_two_tops(rng):
    return {"n": N, "edges": _edges_between_layers(rng, _layers(rng, 2, 6))}


def layered_one_top(rng):
    return {"n": N, "edges": _edges_between_layers(rng, _layers(rng, 1, 6))}
