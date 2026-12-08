"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def solvable_large(rng):
    k = rng.int(1, 100_000)
    # Pairs of moves that cancel: +x and -x, shuffled, so the differences add up to zero.
    moves = []
    for _ in range(N // 2):
        x = rng.int(0, 50)
        moves.append(x)
        moves.append(-x)
    rng.shuffle(moves)
    nums2 = [rng.int(6_000_000, 990_000_000) for _ in range(N)]
    nums1 = [b + k * m for b, m in zip(nums2, moves)]
    return {"nums1": nums1, "nums2": nums2, "k": k}


def unsolvable_large(rng):
    k = rng.int(2, 100_000)
    moves = []
    for _ in range(N // 2):
        x = rng.int(0, 50)
        moves.append(x)
        moves.append(-x)
    rng.shuffle(moves)
    nums2 = [rng.int(6_000_000, 990_000_000) for _ in range(N)]
    nums1 = [b + k * m for b, m in zip(nums2, moves)]
    # One value is off by 1, which no multiple of k can fix.
    spot = rng.int(0, N - 1)
    nums1[spot] += 1
    return {"nums1": nums1, "nums2": nums2, "k": k}


def equal_large_zero_k(rng):
    nums2 = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"nums1": list(nums2), "nums2": nums2, "k": 0}
