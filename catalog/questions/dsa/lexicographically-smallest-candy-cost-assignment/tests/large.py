N = 100_000


def random_ranges(rng):
    triples = []
    for _ in range(N):
        left = rng.int(1, N)
        right = rng.int(left, N)
        triples.append([left, right, rng.int(1, 10_000)])
    return {"m": N, "triples": triples}


def point_ranges(rng):
    # Each purchase is a single candy at the limit, so counts are multiples of 10,000 and many tie.
    triples = []
    for _ in range(N):
        spot = rng.int(1, N)
        triples.append([spot, spot, 10_000])
    return {"m": N, "triples": triples}


def full_span(rng):
    # Every triple covers all candies at the limit, so every count is equal and the answer is 1 to m in order.
    return {"m": N, "triples": [[1, N, 10_000] for _ in range(N)]}
