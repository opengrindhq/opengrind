"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000


def random_seats(rng):
    # About half the seats taken at random, with the first seat empty and the second taken.
    seats = [rng.int(0, 1) for _ in range(N)]
    seats[0] = 0
    seats[1] = 1
    return {"seats": seats}


def sparse_seats(rng):
    # Thirty people scattered over a long, mostly empty row.
    seats = [0] * N
    for i in rng.sample(list(range(N)), 30):
        seats[i] = 1
    return {"seats": seats}
