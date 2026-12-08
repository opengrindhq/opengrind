"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
# x values for points on the line y = 2x + 1, kept so that both coordinates stay within 10^4.
DOMAIN = [i - 4000 for i in range(8001)]


def line_random(rng):
    xs = rng.sample(DOMAIN, N)
    return {"coordinates": [[x, 2 * x + 1] for x in xs]}


def line_broken(rng):
    # Every point but the last is on the line; the last one is pulled off it.
    xs = rng.sample(DOMAIN, N)
    points = [[x, 2 * x + 1] for x in xs[:-1]]
    last = xs[-1]
    points.append([last, 2 * last + 5])
    return {"coordinates": points}
