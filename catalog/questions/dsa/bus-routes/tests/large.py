"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def one_long_route(rng):
    # One bus with 100,000 different stops. The trip rides that single bus.
    stops = rng.sample(range(1_000_000), 100_000)
    return {"routes": [stops], "source": stops[7], "target": stops[99_990]}


def chained_routes(rng):
    # 500 buses, each with 200 stops, and each overlapping the next bus by 100 stops,
    # so a trip has to hop along the line one bus at a time.
    routes = [[100 * i + j for j in range(200)] for i in range(500)]
    return {"routes": routes, "source": 0, "target": 50_099}


def hub_star(rng):
    # Every bus shares stop 0, so any two buses meet there. Source and target sit on buses 3 and 470.
    routes = []
    for _ in range(500):
        routes.append([0] + rng.sample(range(1, 1_000_000), 199))
    return {"routes": routes, "source": routes[3][1], "target": routes[470][1]}
