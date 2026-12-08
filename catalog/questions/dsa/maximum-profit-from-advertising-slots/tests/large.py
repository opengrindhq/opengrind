"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_requests(rng):
    # 200 companies, each asking for a few random slots, with random payments.
    payments = [rng.int(1, 10_000) for _ in range(200)]
    requests = [rng.sample(range(200), rng.int(1, 6)) for _ in range(200)]
    return {"slots": 200, "payments": payments, "requests": requests}


def wide_requests(rng):
    # Fewer companies, each asking for most of the slots, so many placements have to shift.
    payments = [rng.int(1, 10_000) for _ in range(120)]
    requests = [rng.sample(range(200), rng.int(60, 100)) for _ in range(120)]
    return {"slots": 200, "payments": payments, "requests": requests}


def pool_at_limit(rng):
    # 200 companies all paying the most, but every request is inside 150 slots, so at most 150 can place.
    payments = [10_000] * 200
    requests = [rng.sample(range(150), rng.int(1, 4)) for _ in range(200)]
    return {"slots": 200, "payments": payments, "requests": requests}
