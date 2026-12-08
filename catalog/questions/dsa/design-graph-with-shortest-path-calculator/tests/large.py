"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
MAX_COST = 10**6


def _pairs():
    # Every ordered pair of distinct nodes, as [from, to].
    return [[u, v] for u in range(N) for v in range(N) if u != v]


def dense_graph(rng):
    pairs = _pairs()  # 9,900 pairs
    rng.shuffle(pairs)
    edges = [[u, v, rng.int(1, MAX_COST)] for u, v in pairs[:9800]]
    later = [[u, v, rng.int(1, MAX_COST)] for u, v in pairs[9800:9900]]
    calls, inputs = ["Graph"], [[N, edges]]
    for k in range(100):
        calls.append("shortest_path")
        inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
        calls.append("add_edge")
        inputs.append([later[k]])
    return {"calls": calls, "inputs": inputs}


def chain_back_and_forth(rng):
    # A path from 0 to 99 with maximal costs. Reverse edges arrive one at a time, and each query asks for the
    # way back from 99 to 0, which only exists once the whole reverse chain is in.
    edges = [[i, i + 1, MAX_COST] for i in range(N - 1)]
    calls, inputs = ["Graph"], [[N, edges]]
    for k in range(N - 1):
        calls.append("add_edge")
        inputs.append([[k + 1, k, rng.int(1, MAX_COST)]])
        calls.append("shortest_path")
        inputs.append([N - 1, 0])
    return {"calls": calls, "inputs": inputs}


def sparse_random(rng):
    chosen = rng.sample(_pairs(), 160)
    edges = [[u, v, rng.int(1, MAX_COST)] for u, v in chosen[:60]]
    later = [[u, v, rng.int(1, MAX_COST)] for u, v in chosen[60:]]
    calls, inputs = ["Graph"], [[N, edges]]
    for k in range(100):
        calls.append("shortest_path")
        inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
        calls.append("add_edge")
        inputs.append([later[k]])
    return {"calls": calls, "inputs": inputs}
