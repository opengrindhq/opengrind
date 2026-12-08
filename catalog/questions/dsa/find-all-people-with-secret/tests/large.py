"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_meetings(rng):
    # Random pairs at random times, all at the limits in size.
    meetings = []
    for _ in range(N):
        x = rng.int(0, N - 1)
        y = rng.int(0, N - 2)
        if y >= x:
            y += 1
        meetings.append([x, y, rng.int(1, 100_000)])
    return {"n": N, "meetings": meetings, "first_person": rng.int(1, N - 1)}


def chain_moment(rng):
    # Persons 1 to n-1 form a line of meetings, all at one moment, listed in order.
    # Person 0 is not part of it, and the secret starts at the far end, so it moves one link per sweep.
    meetings = [[i, i + 1, 7] for i in range(1, N - 1)]
    return {"n": N, "meetings": meetings, "first_person": N - 1}


def few_moments(rng):
    # The same random pairs, but only five moments, so each moment holds many meetings.
    meetings = []
    for _ in range(N):
        x = rng.int(0, N - 1)
        y = rng.int(0, N - 2)
        if y >= x:
            y += 1
        meetings.append([x, y, rng.int(1, 5)])
    return {"n": N, "meetings": meetings, "first_person": rng.int(1, N - 1)}
