N = 100000


def random_nodes(rng):
    positions = [rng.int(0, 1000000000) for _ in range(N)]
    threshold = rng.int(0, 10000)
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {"positions": positions, "threshold": threshold, "queries": queries}


def chain_nodes(rng):
    # Positions 10,000 apart: each neighbour on the line is exactly the threshold away, so one long chain.
    positions = [i * 10000 for i in range(N)]
    rng.shuffle(positions)
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {"positions": positions, "threshold": 10000, "queries": queries}


def spread_nodes(rng):
    # Positions 9,000 apart with threshold 8,999: no two different nodes connect.
    positions = [i * 9000 for i in range(N)]
    rng.shuffle(positions)
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {"positions": positions, "threshold": 8999, "queries": queries}
