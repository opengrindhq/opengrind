def min_total_distance(workers, bikes):
    # Wrong on purpose: each worker takes its nearest bike, and two workers may take the same bike.
    total = 0
    for wx, wy in workers:
        total += min(abs(wx - bx) + abs(wy - by) for bx, by in bikes)
    return total
