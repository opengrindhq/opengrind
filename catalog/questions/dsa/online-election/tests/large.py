"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 5000
QUERIES = 10_000
TIME_MAX = 1_000_000_000


def _election(persons, times, queries):
    return {
        "calls": ["TopVotedCandidate"] + ["q"] * len(queries),
        "inputs": [[persons, times]] + [[t] for t in queries],
    }


def random_election(rng):
    persons = [rng.int(0, N - 1) for _ in range(N)]
    times = sorted(rng.sample(range(0, TIME_MAX + 1), N))
    queries = [rng.int(times[0], TIME_MAX) for _ in range(QUERIES)]
    return _election(persons, times, queries)


def alternating_election(rng):
    persons = [i % 2 for i in range(N)]
    times = [i * 200_000 for i in range(N)]
    queries = [rng.int(0, TIME_MAX) for _ in range(QUERIES)]
    return _election(persons, times, queries)


def single_candidate(rng):
    persons = [N - 1] * N
    times = list(range(N))
    queries = [rng.int(0, N - 1) for _ in range(QUERIES)]
    return _election(persons, times, queries)
