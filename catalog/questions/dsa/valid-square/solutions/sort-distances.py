def valid_square(p1, p2, p3, p4):
    points = [p1, p2, p3, p4]
    dists = []
    for i in range(4):
        for j in range(i + 1, 4):
            p, q = points[i], points[j]
            dx = p[0] - q[0]
            dy = p[1] - q[1]
            squared = dx * dx + dy * dy  # squared, so no square roots are needed
            dists.append(squared)
    dists.sort()
    side = dists[0]
    sides_match = side > 0 and side == dists[1] == dists[2] == dists[3]
    first_diagonal_fits = dists[4] == 2 * side
    second_diagonal_fits = dists[5] == 2 * side
    return sides_match and first_diagonal_fits and second_diagonal_fits
