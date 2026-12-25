def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    order = sorted(asteroids)
    current = mass
    for a in order:
        if a > current:
            return False
        current += a
    return True
