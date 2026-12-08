def number_of_pairs(points):
    # Sort by x ascending, then y descending: Bob's point always comes after Alice's in this order.
    pts = sorted(points, key=lambda p: (p[0], -p[1]))
    n = len(pts)
    count = 0
    for i in range(n):
        ay = pts[i][1]
        top = float("-inf")  # highest height among the candidates passed so far
        for j in range(i + 1, n):
            by = pts[j][1]
            if by > ay:
                continue
            if by > top:
                count += 1
                top = by
    return count
