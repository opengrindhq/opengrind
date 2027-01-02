import math


def get_min_dist_sum(positions: list[list[int]]) -> float:
    rounds = 60  # each round keeps two thirds of a range

    def total_at(x: float, y: float) -> float:
        return sum(math.hypot(px - x, py - y) for px, py in positions)

    def best_on_line(x: float) -> float:
        # The smallest total for a centre anywhere on the vertical line at x.
        low = min(py for _, py in positions)
        high = max(py for _, py in positions)
        for _ in range(rounds):
            a = low + (high - low) / 3
            b = high - (high - low) / 3
            if total_at(x, a) <= total_at(x, b):
                high = b
            else:
                low = a
        return total_at(x, (low + high) / 2)

    low = min(px for px, _ in positions)
    high = max(px for px, _ in positions)
    for _ in range(rounds):
        a = low + (high - low) / 3
        b = high - (high - low) / 3
        if best_on_line(a) <= best_on_line(b):
            high = b
        else:
            low = a
    return best_on_line((low + high) / 2)
