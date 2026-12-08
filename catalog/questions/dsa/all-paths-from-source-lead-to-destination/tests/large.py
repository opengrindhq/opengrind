"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N_CHAIN = 10_000
N_DAG = 5_000


def chain(rng):
    # One line of nodes from the source to the destination.
    edges = [[i, i + 1] for i in range(N_CHAIN - 1)]
    return {"n": N_CHAIN, "edges": edges, "source": 0, "destination": N_CHAIN - 1}


def _forward_dag(rng):
    # Every node but the last gets one road to a later node, so the last node is the only dead end.
    # Extra roads also only go forward, so there are no loops.
    seen = set()
    for i in range(N_DAG - 1):
        seen.add((i, rng.int(i + 1, N_DAG - 1)))
    for _ in range(4_000):
        a = rng.int(0, N_DAG - 2)
        seen.add((a, rng.int(a + 1, N_DAG - 1)))
    return sorted(seen)


def forward_dag(rng):
    edges = [[a, b] for a, b in _forward_dag(rng)]
    return {"n": N_DAG, "edges": edges, "source": 0, "destination": N_DAG - 1}


def forward_dag_with_exit(rng):
    # The same forward map, plus one road out of the destination back to the first node.
    edges = [[a, b] for a, b in _forward_dag(rng)]
    edges.append([N_DAG - 1, 0])
    return {"n": N_DAG, "edges": edges, "source": 0, "destination": N_DAG - 1}
