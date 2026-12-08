"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ITEMS = ["Dish " + chr(65 + i) for i in range(26)]
GUESTS = ["Guest " + chr(65 + i) for i in range(26)]


def random_orders(rng):
    orders = []
    for _ in range(50000):
        orders.append([GUESTS[rng.int(0, 25)], str(rng.int(1, 500)), ITEMS[rng.int(0, 25)]])
    return {"orders": orders}


def one_table_one_item(rng):
    # Every order is the same: one guest, one item, the last table.
    return {"orders": [[GUESTS[0], "500", ITEMS[0]] for _ in range(50000)]}


def spread_tables(rng):
    orders = []
    for i in range(50000):
        orders.append([GUESTS[i % 26], str(i % 500 + 1), ITEMS[rng.int(0, 25)]])
    return {"orders": orders}
