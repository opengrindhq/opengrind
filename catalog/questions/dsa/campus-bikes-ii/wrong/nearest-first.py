def min_total_distance(workers, bikes):
    # Wrong on purpose: each worker in turn takes the nearest bike that is still free.
    taken = set()
    total = 0
    for wx, wy in workers:
        best_j, best_d = None, None
        for j, (bx, by) in enumerate(bikes):
            if j in taken:
                continue
            d = abs(wx - bx) + abs(wy - by)
            if best_d is None or d < best_d:
                best_j, best_d = j, d
        taken.add(best_j)
        total += best_d
    return total
