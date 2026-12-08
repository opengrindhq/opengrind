"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the calls and their inputs."""

N = 100_000


def random_sparse(rng):
    nums = [rng.int(1, 100) if rng.int(0, 99) < 3 else 0 for _ in range(N)]
    vec = [rng.int(0, 100) for _ in range(N)]
    return {"calls": ["SparseVector", "dot_product"], "inputs": [[nums], [vec]]}


def dense_max(rng):
    # Every entry at the limit: the largest possible answer, 100 × 100 × 100,000.
    return {"calls": ["SparseVector", "dot_product"], "inputs": [[[100] * N], [[100] * N]]}


def tail_only(rng):
    # Only the last few entries are nonzero, so the nonzero positions are far apart.
    nums = [0] * N
    for i in range(N - 4, N):
        nums[i] = rng.int(1, 100)
    vec = [rng.int(0, 100) for _ in range(N)]
    return {"calls": ["SparseVector", "dot_product"], "inputs": [[nums], [vec]]}
