"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def far_robots(rng):
    # 100 robots stacked at the far left, one factory with room for all of them at the far right.
    return {"robot": [-10**9 + i for i in range(100)], "factory": [[10**9, 100]]}


def random_spread(rng):
    robot = []
    while len(robot) < 100:
        v = rng.int(-10**9, 10**9)
        if v not in robot:
            robot.append(v)
    factory = []
    taken = []
    while len(factory) < 100:
        v = rng.int(-10**9, 10**9)
        if v not in taken:
            taken.append(v)
            factory.append([v, 1])
    return {"robot": robot, "factory": factory}


def rising_line(rng):
    # Robots on the even positions, factories on the odd ones, two rooms each: no shortcut skips the search.
    return {"robot": [2 * i for i in range(100)], "factory": [[2 * i + 1, 2] for i in range(50)]}


def crowded_line(rng):
    robot = []
    while len(robot) < 100:
        v = rng.int(-1000, 1000)
        if v not in robot:
            robot.append(v)
    factory = []
    taken = []
    while len(factory) < 100:
        v = rng.int(-1000, 1000)
        if v not in taken:
            taken.append(v)
            factory.append([v, 1])
    return {"robot": robot, "factory": factory}
