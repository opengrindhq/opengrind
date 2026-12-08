N = 100_000


def random_max(rng):
    perm = list(range(N))
    rng.shuffle(perm)
    names = ["city" + str(i) for i in range(N)]
    temps = [v * 20 - 1_000_000 for v in perm]
    return {"names": names, "temps": temps, "k": rng.int(1, 5_000)}


def rising_max(rng):
    names = ["city" + str(i) for i in range(N)]
    temps = [i * 20 - 1_000_000 for i in range(N)]
    return {"names": names, "temps": temps, "k": 3}


def full_k(rng):
    perm = list(range(N))
    rng.shuffle(perm)
    names = ["city" + str(i) for i in range(N)]
    temps = [v * 20 - 1_000_000 for v in perm]
    return {"names": names, "temps": temps, "k": N}
