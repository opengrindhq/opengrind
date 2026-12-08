N = 100_000


def random_logs(rng):
    first_customers = [rng.int(1, 2_000) for _ in range(N)]
    first_pages = [rng.int(1, 10_000) for _ in range(N)]
    second_customers = [rng.int(1, 2_000) for _ in range(N)]
    second_pages = [rng.int(1, 10_000) for _ in range(N)]
    return {"first_customers": first_customers, "first_pages": first_pages, "second_customers": second_customers, "second_pages": second_pages}


def sparse_logs(rng):
    first_customers = [rng.int(1, 1_000_000) for _ in range(N)]
    first_pages = [rng.int(1, 10_000) for _ in range(N)]
    second_customers = [rng.int(1, 1_000_000) for _ in range(N)]
    second_pages = [rng.int(1, 10_000) for _ in range(N)]
    return {"first_customers": first_customers, "first_pages": first_pages, "second_customers": second_customers, "second_pages": second_pages}


def full_overlap(rng):
    ids = list(range(1, N + 1))
    first_customers = ids[:]
    rng.shuffle(first_customers)
    second_customers = ids[:]
    rng.shuffle(second_customers)
    return {"first_customers": first_customers, "first_pages": [10_000] * N, "second_customers": second_customers, "second_pages": [1] * N}
