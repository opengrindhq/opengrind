"""Generators for the speed-up phase's large tests. Each takes the seeded `rng` (catalog/schema/rng.py)
and returns the calls and inputs of one test. Expected outputs come from running the reference, never
from here.

The city is 100 km across, centred on (0, 0). A few big districts overlap each other, and thousands of
small zones sit on top of them: star-shaped blocks with five to nine corners, and upright rectangles on
round coordinates. Corners are listed either way round, starting anywhere. Orders land inside zones, on
their corners, on their sides, level with a corner, and anywhere at all. Every number is an integer,
so no float is involved in making a test.
"""
from math import gcd

HALF = 50_000  # the city runs from -50 km to 50 km both ways
# 24 directions, 15 degrees apart, as integer vectors of length about 1000.
TURNS = [(1000, 0), (966, 259), (866, 500), (707, 707), (500, 866), (259, 966), (0, 1000), (-259, 966),
         (-500, 866), (-707, 707), (-866, 500), (-966, 259), (-1000, 0), (-966, -259), (-866, -500),
         (-707, -707), (-500, -866), (-259, -966), (0, -1000), (259, -966), (500, -866), (707, -707),
         (866, -500), (966, -259)]


def star(rng, cx, cy, radius, corners):
    """A star-shaped polygon around (cx, cy): one corner per chosen direction, each at its own distance."""
    # Every gap between neighbouring directions is under half a turn, so the centre is strictly inside
    # and the sides never cross each other, as the statement promises.
    while True:
        picks = sorted(rng.sample(range(len(TURNS)), corners))
        gaps = [b - a for a, b in zip(picks, picks[1:])] + [picks[0] + len(TURNS) - picks[-1]]
        if max(gaps) < len(TURNS) // 2:
            break
    out = []
    for k in picks:
        dx, dy = TURNS[k]
        r = radius // 2 + rng.int(0, radius // 2)
        out.append([cx + dx * r // 1000, cy + dy * r // 1000])
    return out


def rectangle(rng):
    x = rng.int(-HALF // 500, HALF // 500 - 4) * 500
    y = rng.int(-HALF // 500, HALF // 500 - 4) * 500
    w, h = rng.int(1, 8) * 250, rng.int(1, 8) * 250
    return [[x, y], [x + w, y], [x + w, y + h], [x, y + h]]


def drawn(rng, corners):
    """The corners as a map tool might send them: either way round, starting at any corner."""
    if rng.int(0, 1):
        corners = corners[::-1]
    start = rng.int(0, len(corners) - 1)
    return corners[start:] + corners[:start]


def city(rng, blocks):
    """[(id, corners)]: 16 districts, then `blocks` small zones."""
    zones = []
    for i in range(16):
        cx, cy = rng.int(-35_000, 35_000), rng.int(-35_000, 35_000)
        zones.append((f"d{i + 1}", drawn(rng, star(rng, cx, cy, rng.int(8_000, 18_000), rng.int(8, 14)))))
    for i in range(blocks):
        if rng.int(1, 10) <= 2:
            corners = rectangle(rng)
        else:
            cx, cy = rng.int(-HALF + 800, HALF - 800), rng.int(-HALF + 800, HALF - 800)
            corners = star(rng, cx, cy, rng.int(200, 800), rng.int(5, 9))
        zones.append((f"z{i + 1}", drawn(rng, corners)))
    return zones


def address(rng, zones):
    """A point an order might come from, picked to land on the cases that matter."""
    kind = rng.int(1, 20)
    _, corners = zones[rng.int(0, len(zones) - 1)]
    a = corners[rng.int(0, len(corners) - 1)]
    if kind <= 8:  # near the middle of a zone
        xs, ys = [c[0] for c in corners], [c[1] for c in corners]
        return [rng.int(min(xs), max(xs)), rng.int(min(ys), max(ys))]
    if kind <= 10:  # on a corner
        return list(a)
    if kind <= 13:  # on a side, at an integer point of it
        b = corners[(corners.index(a) + 1) % len(corners)]
        dx, dy = b[0] - a[0], b[1] - a[1]
        g = gcd(abs(dx), abs(dy))
        t = rng.int(0, g)
        return [a[0] + dx // g * t, a[1] + dy // g * t]
    if kind <= 16:  # level with a corner
        return [a[0] + rng.int(-1500, 1500), a[1]]
    return [rng.int(-HALF - 2000, HALF + 2000), rng.int(-HALF - 2000, HALF + 2000)]


def checks(rng, zones, count):
    """Questions after the orders: how many orders some zones had, and a few addresses."""
    out = []
    for _ in range(count):
        out.append(("orders_in", [zones[rng.int(0, len(zones) - 1)][0]]))
        out.append(("zone_at", address(rng, zones)))
    return out


def build(steps):
    return {"calls": ["DeliveryZones"] + [name for name, _ in steps], "inputs": [[]] + [args for _, args in steps]}


def many_orders(rng):
    """A whole city of zones, then a day of orders."""
    zones = city(rng, 12_000)
    steps = [("add_zone", [zone, corners]) for zone, corners in zones]
    steps += [("place_order", [f"o{i + 1}"] + address(rng, zones)) for i in range(100_000)]
    return build(steps + checks(rng, zones, 50))


def zones_arrive_with_orders(rng):
    """Zones drawn one by one while orders keep coming in."""
    zones = city(rng, 4_000)
    steps, order = [], 0
    for i, (zone, corners) in enumerate(zones):
        steps.append(("add_zone", [zone, corners]))
        for _ in range(3):
            order += 1
            steps.append(("place_order", [f"o{order}"] + address(rng, zones[:i + 1])))
    return build(steps + checks(rng, zones, 50))
