# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_day(rng):
    # Random windows and random jobs, both lists at the size limit.
    partners = []
    for _ in range(N):
        start = rng.int(0, 23)
        partners.append([start, rng.int(start + 1, 24)])
    jobs = []
    for _ in range(N):
        start = rng.int(0, 23)
        jobs.append([start, rng.int(start + 1, 24)])
    return {"partners": partners, "jobs": jobs}


def whole_day_partners(rng):
    # Every partner works the whole day, so jobs can be covered; the jobs vary.
    partners = [[0, 24] for _ in range(N)]
    jobs = []
    for _ in range(N):
        start = rng.int(0, 23)
        jobs.append([start, rng.int(start + 1, 24)])
    return {"partners": partners, "jobs": jobs}


def no_fit(rng):
    # Partners work hours 1 to 23 and every job spans the whole day, so no job is covered.
    return {"partners": [[1, 23] for _ in range(N)], "jobs": [[0, 24] for _ in range(N)]}
