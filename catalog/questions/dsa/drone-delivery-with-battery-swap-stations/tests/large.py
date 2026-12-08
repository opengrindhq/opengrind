# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_map(rng):
    # A 40 by 40 field: about 60% open, 20% no-fly, 20% kiosks. Depot and customer stay open.
    grid = []
    for r in range(40):
        row = []
        for c in range(40):
            roll = rng.int(0, 9)
            row.append(0 if roll < 6 else (1 if roll < 8 else 2))
        grid.append(row)
    grid[0][0] = 0
    grid[39][39] = 0
    return {"grid": grid, "battery": rng.int(10, 30), "vouchers": rng.int(0, 3)}


def kiosk_lattice(rng):
    # Kiosks along every seventh diagonal, so most routes must swap more than once.
    grid = [[2 if (r + c) % 7 == 0 else 0 for c in range(40)] for r in range(40)]
    grid[0][0] = 0
    grid[39][39] = 0
    return {"grid": grid, "battery": rng.int(20, 30), "vouchers": 3}


def open_field(rng):
    # No kiosks and the largest battery: the customer is out of reach, and the search must cover every cell.
    grid = [[0] * 40 for _ in range(40)]
    return {"grid": grid, "battery": 30, "vouchers": 3}
