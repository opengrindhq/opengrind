"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000
OPS = 50_000


def chain_unions(rng):
    calls = ["DisjointSet"]
    inputs = [[N]]
    for i in range(N - 1):
        calls.append("union_by_size")
        inputs.append([i, i + 1])
    for _ in range(10_000):
        calls.append("find")
        inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
    return {"calls": calls, "inputs": inputs}


def random_operations(rng):
    names = ["union_by_rank", "union_by_size", "find"]
    calls = ["DisjointSet"]
    inputs = [[N]]
    for _ in range(OPS):
        calls.append(names[rng.int(0, 2)])
        inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
    return {"calls": calls, "inputs": inputs}


def even_ids_only(rng):
    calls = ["DisjointSet"]
    inputs = [[N]]
    for _ in range(5_000):
        calls.append("union_by_rank")
        inputs.append([2 * rng.int(0, N // 2 - 1), 2 * rng.int(0, N // 2 - 1)])
    for _ in range(5_000):
        calls.append("find")
        inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
    return {"calls": calls, "inputs": inputs}
