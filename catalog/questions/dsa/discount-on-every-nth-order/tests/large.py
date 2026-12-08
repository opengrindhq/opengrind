"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name.
Expected outputs are computed by the build, never written here."""


def _shop(n, discount, products, prices, sales):
    calls = ["Cashier"] + ["get_bill"] * len(sales)
    inputs = [[n, discount, products, prices]] + [[product, amount] for product, amount in sales]
    return {"calls": calls, "inputs": inputs}


def _sale(rng, products, lines_low, lines_high):
    chosen = rng.sample(products, rng.int(lines_low, lines_high))
    return chosen, [rng.int(1, 1000) for _ in chosen]


def large_catalogue(rng):
    products = rng.sample(range(1, 201), 200)
    prices = [rng.int(1, 1000) for _ in products]
    sales = [_sale(rng, products, 1, 200) for _ in range(1000)]
    return _shop(7, 37, products, prices, sales)


def large_every_checkout(rng):
    products = rng.sample(range(1, 201), 200)
    prices = [rng.int(1, 1000) for _ in products]
    sales = [_sale(rng, products, 1, 5) for _ in range(1000)]
    return _shop(1, 99, products, prices, sales)


def large_rare_discount(rng):
    products = rng.sample(range(1, 201), 200)
    prices = [rng.int(1, 1000) for _ in products]
    sales = [_sale(rng, products, 1, 20) for _ in range(1000)]
    return _shop(10000, 100, products, prices, sales)
