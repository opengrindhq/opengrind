def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    remaining = list(asteroids)
    while remaining:
        # Scan every asteroid left and take the largest one the planet can beat right now.
        best = -1
        for a in remaining:
            if a <= mass and a > best:
                best = a
        if best < 0:
            return False
        remaining.remove(best)
        mass += best
    return True
