def is_boomerang(points):
    def step(start, end):
        # How far across, and how far up, from one point to another.
        return end[0] - start[0], end[1] - start[1]

    first, second, third = points
    across2, up2 = step(first, second)
    across3, up3 = step(first, third)
    # Both steps run along one line exactly when these two match. No division, so a zero is fine.
    product1 = across2 * up3
    product2 = across3 * up2
    straight = product1 == product2
    return not straight
