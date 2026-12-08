N = 100_000


def random_row(rng):
    names = ["u" + str(i) for i in range(N)]
    departments = ["d" + str(rng.int(0, 99)) for _ in range(N)]
    last_seen = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"names": names, "departments": departments, "last_seen": last_seen}


def many_departments(rng):
    names = ["u" + str(i) for i in range(N)]
    departments = ["d" + str(rng.int(0, 99_999)) for _ in range(N)]
    last_seen = [rng.int(0, 1_000) for _ in range(N)]
    return {"names": names, "departments": departments, "last_seen": last_seen}


def all_equal_row(rng):
    names = ["u" + str(i) for i in range(N)]
    departments = ["d" + str(i % 3) for i in range(N)]
    last_seen = [1_000_000_000] * N
    return {"names": names, "departments": departments, "last_seen": last_seen}
