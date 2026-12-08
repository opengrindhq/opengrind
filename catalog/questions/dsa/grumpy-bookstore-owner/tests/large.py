"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000


def random_day(rng):
    # Random visitors and random grumpiness; a run of about a third to a half of the day.
    customers = [rng.int(0, 1000) for _ in range(N)]
    grumpy = [rng.int(0, 1) for _ in range(N)]
    return {"customers": customers, "grumpy": grumpy, "minutes": rng.int(N // 3, N // 2)}


def calm_at_the_limits(rng):
    # Grumpy all day with busy minutes: every run earns, so the answer is the best run's total.
    customers = [rng.int(900, 1000) for _ in range(N)]
    grumpy = [1] * N
    return {"customers": customers, "grumpy": grumpy, "minutes": rng.int(N // 2, N // 2 + 5000)}


def busy_middle(rng):
    # Quiet, calm ends and a long grumpy stretch in the middle. The best run sits inside it.
    customers = [rng.int(0, 10) for _ in range(N)]
    grumpy = [0] * N
    middle = N // 2
    for i in range(middle - 3000, middle + 3000):
        grumpy[i] = 1
        customers[i] = rng.int(500, 1000)
    return {"customers": customers, "grumpy": grumpy, "minutes": 4000}
