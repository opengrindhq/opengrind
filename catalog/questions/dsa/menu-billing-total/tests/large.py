def random_menu(rng):
    n = 100_000
    codes = [f"C{i:06d}" for i in range(n)]
    names = [f"Item {i}" for i in range(n)]
    prices = [rng.int(0, 10_000) for _ in range(n)]
    order = [codes[rng.int(0, n - 1)] for _ in range(n)]
    return {"codes": codes, "names": names, "prices": prices, "order": order}


def full_order(rng):
    n = 100_000
    codes = [f"C{i:06d}" for i in range(n)]
    names = [f"Item {i}" for i in range(n)]
    prices = [10_000] * n
    order = list(codes)
    return {"codes": codes, "names": names, "prices": prices, "order": order}


def shuffled_order(rng):
    n = 100_000
    codes = [f"C{i:06d}" for i in range(n)]
    names = [f"Item {i}" for i in range(n)]
    prices = [rng.int(0, 10_000) for _ in range(n)]
    order = list(codes)
    rng.shuffle(order)
    return {"codes": codes, "names": names, "prices": prices, "order": order}
