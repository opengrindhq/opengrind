"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def overlap_row(rng):
    # Two sorted lists drawn from a small range, so many values repeat and many match.
    a = sorted(rng.int(1, 200_000) for _ in range(N))
    b = sorted(rng.int(1, 200_000) for _ in range(N))
    return {"list1": a, "list2": b}


def wide_row(rng):
    # Half of the second list copies the first, the rest is spread across the full value range.
    a = sorted(rng.int(1, 1_000_000_000) for _ in range(N))
    extra = [rng.int(1, 1_000_000_000) for _ in range(N // 2)]
    b = sorted(a[::2] + extra)
    return {"list1": a, "list2": b}


def parity_split(rng):
    # The first list is all odd, the second all even, so nothing is common.
    a = sorted(2 * rng.int(0, 499_999_999) + 1 for _ in range(N))
    b = sorted(2 * rng.int(1, 500_000_000) for _ in range(N))
    return {"list1": a, "list2": b}
