N_PEOPLE = 1000


def common_window(rng):
    people = []
    for _ in range(N_PEOPLE):
        flat = []
        for _ in range(99):
            s = rng.int(0, 999000000)
            flat.append(s)
            flat.append(s + rng.int(0, 1000))
        flat.append(500000000)
        flat.append(600000000 + rng.int(0, 1000))
        people.append(flat)
    return {"people": people}


def two_camps(rng):
    people = []
    for p in range(N_PEOPLE):
        if p % 2 == 0:
            lo, hi = 0, 499000000
        else:
            lo, hi = 501000000, 999000000
        flat = []
        for _ in range(100):
            s = rng.int(lo, hi)
            flat.append(s)
            flat.append(s + rng.int(0, 1000))
        people.append(flat)
    return {"people": people}


def full_camp(rng):
    return {"people": [[0, 1000000000] for _ in range(N_PEOPLE)]}
