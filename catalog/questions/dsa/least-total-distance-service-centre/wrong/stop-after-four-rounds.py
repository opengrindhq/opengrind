import math


def get_min_dist_sum(positions: list[list[int]]) -> float:
    # Wrong on purpose: the right moves, stopped before the centre has settled.
    def total_at(x: float, y: float) -> float:
        return sum(math.hypot(px - x, py - y) for px, py in positions)

    x = sum(p[0] for p in positions) / len(positions)
    y = sum(p[1] for p in positions) / len(positions)
    # The lists and the shown total are rounded, for reading only.
    place = [round(x, 2), round(y, 2)]
    path = [place]
    distances = []
    weights = []
    shown_total = round(total_at(x, y), 2)
    rounds = 4
    for turn in range(1, rounds + 1):
        away = [math.hypot(px - x, py - y) for px, py in positions]
        pull = [1 / d if d > 1e-12 else 0.0 for d in away]
        distances = [round(d, 2) for d in away]
        weights = [round(w, 2) for w in pull]
        if sum(pull) == 0:
            break
        x = sum(w * p[0] for w, p in zip(pull, positions)) / sum(pull)
        y = sum(w * p[1] for w, p in zip(pull, positions)) / sum(pull)
        place = [round(x, 2), round(y, 2)]
        path.append(place)
        shown_total = round(total_at(x, y), 2)
    return total_at(x, y)
