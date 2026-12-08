"""Generators for the large tests. Each takes the harness's seeded rng and returns the call names and inputs."""

N = 100_000
OPS = 100_000


def random_stream(rng):
    ratings = [rng.int(0, 1_000_000_000) for _ in range(N)]
    calls = ["RecommendationIndex"]
    inputs = [[ratings]]
    for _ in range(OPS):
        if rng.int(0, 1) == 0:
            calls.append("add_similarity")
            inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
        else:
            calls.append("recommend")
            inputs.append([rng.int(0, N - 1), rng.int(1, 10)])
    return {"calls": calls, "inputs": inputs}


def chain_stream(rng):
    # Links join movies in a random order, so one long group forms before the queries run.
    ratings = [rng.int(0, 1_000_000_000) for _ in range(N)]
    order = list(range(N))
    rng.shuffle(order)
    calls = ["RecommendationIndex"]
    inputs = [[ratings]]
    for i in range(N // 2):
        calls.append("add_similarity")
        inputs.append([order[i], order[i + 1]])
    for _ in range(N // 2):
        calls.append("recommend")
        inputs.append([rng.int(0, N - 1), rng.int(1, 10)])
    return {"calls": calls, "inputs": inputs}


def equal_stream(rng):
    # Every rating is at the limit, so the answer depends only on movie numbers.
    ratings = [1_000_000_000] * N
    calls = ["RecommendationIndex"]
    inputs = [[ratings]]
    for _ in range(OPS):
        if rng.int(0, 9) < 3:
            calls.append("add_similarity")
            inputs.append([rng.int(0, N - 1), rng.int(0, N - 1)])
        else:
            calls.append("recommend")
            inputs.append([rng.int(0, N - 1), rng.int(1, 10)])
    return {"calls": calls, "inputs": inputs}
