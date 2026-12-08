"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def long_chain(rng):
    return {"n": N, "k": 0, "invocations": [[i, i + 1] for i in range(N - 1)]}


def random_calls(rng):
    seen, calls = set(), []
    while len(calls) < 200_000:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a != b and (a, b) not in seen:
            seen.add((a, b))
            calls.append([a, b])
    return {"n": N, "k": rng.int(0, N - 1), "invocations": calls}


def cluster_bug(rng):
    # Methods 0 to 999 form a cluster that method 0 reaches. Nothing outside the cluster calls into it.
    seen, calls = set(), []
    for i in range(999):
        seen.add((i, i + 1))
        calls.append([i, i + 1])
    inside = 0
    while inside < 1000:
        a, b = rng.int(0, 999), rng.int(0, 999)
        if a != b and (a, b) not in seen:
            seen.add((a, b))
            calls.append([a, b])
            inside += 1
    outside = 0
    while outside < 100_000:
        a, b = rng.int(1000, N - 1), rng.int(1000, N - 1)
        if a != b and (a, b) not in seen:
            seen.add((a, b))
            calls.append([a, b])
            outside += 1
    return {"n": N, "k": 0, "invocations": calls}
