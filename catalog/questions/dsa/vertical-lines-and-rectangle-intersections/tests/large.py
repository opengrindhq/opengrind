N = 100000
LO = -1000000000
HI = 1000000000


def random_field(rng):
    lines = [rng.int(LO, HI) for _ in range(N)]
    rects = []
    for _ in range(N):
        x1 = rng.int(LO, HI - 1)
        x2 = rng.int(x1 + 1, HI)
        y1 = rng.int(LO, HI - 1)
        y2 = rng.int(y1 + 1, HI)
        rects.append([x1, y1, x2, y2])
    return {'lines': lines, 'rects': rects}


def rising_field(rng):
    lines = [LO + i * 20000 for i in range(N)]
    rects = [[rng.int(LO, 0), 0, rng.int(1, HI), 1] for _ in range(N)]
    return {'lines': lines, 'rects': rects}


def full_field(rng):
    return {'lines': [0] * N, 'rects': [[LO, 0, HI, 1] for _ in range(N)]}


def small_field(rng):
    lines = [rng.int(-20, 20) for _ in range(8)]
    rects = []
    for _ in range(5):
        x1 = rng.int(-20, 18)
        x2 = rng.int(x1 + 1, 20)
        rects.append([x1, 0, x2, 1])
    return {'lines': lines, 'rects': rects}
